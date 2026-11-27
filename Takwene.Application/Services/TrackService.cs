using Takwene.Application.Abstractions;
using Takwene.Application.Contracts;
using Takwene.Application.Errors;
using Takwene.Domain.Entities;
using Takwene.Domain.Enums;
using Takwene.Domain.Exceptions;

namespace Takwene.Application.Services;

public sealed class TrackService(
    ITrackRepository tracks,
    IArtistRepository artists,
    IUnitOfWork unitOfWork) : ITrackService
{
    public async Task<IReadOnlyList<TrackSummaryResponse>> GetAllAsync(
        int? artistId,
        string? genre,
        string? status,
        CancellationToken cancellationToken)
    {
        var parsedStatus = ParseStatusFilter(status);
        var records = await tracks.GetAllAsync(artistId, genre?.Trim(), parsedStatus, cancellationToken);
        return records
            .Select(track => new TrackSummaryResponse(
                track.Id,
                track.Title,
                track.Artist!.Name,
                track.Genre,
                track.Status))
            .ToArray();
    }

    public async Task<TrackDetailResponse> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        var track = await GetTrackAsync(id, cancellationToken);
        return ToDetails(track);
    }

    public async Task<TrackDetailResponse> CreateAsync(
        CreateTrackRequest request,
        CancellationToken cancellationToken)
    {
        if (await artists.GetByIdAsync(request.ArtistId, cancellationToken) is not { } artist)
        {
            throw new NotFoundException($"Artist {request.ArtistId} was not found.");
        }

        var isrc = request.Isrc.Replace("-", string.Empty, StringComparison.Ordinal).ToUpperInvariant();
        if (await tracks.IsrcExistsAsync(isrc, cancellationToken))
        {
            throw new ConflictException("A track with this ISRC already exists.");
        }

        var track = new Track
        {
            Title = request.Title.Trim(),
            ArtistId = artist.Id,
            Artist = artist,
            Isrc = isrc,
            ReleaseDate = request.ReleaseDate,
            Genre = request.Genre.Trim()
        };
        tracks.Add(track);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return ToDetails(track);
    }

    public async Task<TrackDetailResponse> DistributeAsync(
        int id,
        DistributeTrackRequest request,
        CancellationToken cancellationToken)
    {
        var track = await GetTrackAsync(id, cancellationToken);
        if (track.Status != TrackStatus.Submitted)
        {
            throw new ConflictException("Only Submitted tracks can be distributed.");
        }

        var dspIds = request.DspIds
            ?? throw new InputValidationException(new Dictionary<string, string[]>
            {
                ["dspIds"] = ["At least one DSP ID is required."]
            });
        var duplicateIds = dspIds
            .GroupBy(dspId => dspId)
            .Where(group => group.Count() > 1)
            .Select(group => group.Key)
            .ToArray();
        if (duplicateIds.Length > 0)
        {
            throw new ConflictException($"Duplicate DSP IDs were supplied: {string.Join(", ", duplicateIds)}.");
        }

        var alreadyDistributed = dspIds
            .Where(dspId => track.Distributions.Any(distribution => distribution.DspId == dspId))
            .ToArray();
        if (alreadyDistributed.Length > 0)
        {
            throw new ConflictException(
                $"The track already has a distribution for DSP IDs: {string.Join(", ", alreadyDistributed)}.");
        }

        var missingDspIds = await tracks.FindMissingDspIdsAsync(dspIds, cancellationToken);
        if (missingDspIds.Count > 0)
        {
            throw new InputValidationException(new Dictionary<string, string[]>
            {
                ["dspIds"] = [$"Unknown DSP IDs: {string.Join(", ", missingDspIds)}."]
            });
        }

        var submittedAt = DateTimeOffset.UtcNow;
        foreach (var dspId in dspIds)
        {
            track.Distributions.Add(new TrackDistribution
            {
                TrackId = track.Id,
                DspId = dspId,
                SubmittedAt = submittedAt,
                Status = DistributionStatus.Pending
            });
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return ToDetails(await GetTrackAsync(id, cancellationToken));
    }

    public async Task<TrackDetailResponse> ChangeStatusAsync(
        int id,
        ChangeTrackStatusRequest request,
        CancellationToken cancellationToken)
    {
        var requestedStatus = ParseRequiredStatus(request.Status);
        var track = await GetTrackAsync(id, cancellationToken);
        try
        {
            track.ChangeStatus(requestedStatus);
        }
        catch (InvalidTrackStatusTransitionException exception)
        {
            throw new ConflictException(exception.Message);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return ToDetails(track);
    }

    private async Task<Track> GetTrackAsync(int id, CancellationToken cancellationToken) =>
        await tracks.GetDetailsAsync(id, cancellationToken)
        ?? throw new NotFoundException($"Track {id} was not found.");

    private static TrackStatus? ParseStatusFilter(string? status)
    {
        if (string.IsNullOrWhiteSpace(status))
        {
            return null;
        }

        if (TryParseNamedStatus(status, out var parsed))
        {
            return parsed;
        }

        throw new InputValidationException(new Dictionary<string, string[]>
        {
            ["status"] = ["Status must be Draft, Submitted, or Distributed."]
        });
    }

    private static TrackStatus ParseRequiredStatus(string status)
    {
        if (TryParseNamedStatus(status, out var parsed))
        {
            return parsed;
        }

        throw new InputValidationException(new Dictionary<string, string[]>
        {
            ["status"] = ["Status must be Draft, Submitted, or Distributed."]
        });
    }

    private static bool TryParseNamedStatus(string value, out TrackStatus status)
    {
        var name = Enum.GetNames<TrackStatus>()
            .FirstOrDefault(candidate => string.Equals(candidate, value, StringComparison.OrdinalIgnoreCase));
        if (name is not null && Enum.TryParse(name, true, out status))
        {
            return true;
        }

        status = default;
        return false;
    }

    private static TrackDetailResponse ToDetails(Track track) =>
        new(
            track.Id,
            track.Title,
            track.ArtistId,
            track.Artist!.Name,
            track.Isrc,
            track.ReleaseDate,
            track.Genre,
            track.Status,
            track.Distributions
                .OrderBy(distribution => distribution.Dsp!.Name)
                .Select(distribution => new TrackDistributionResponse(
                    distribution.DspId,
                    distribution.Dsp!.Name,
                    distribution.SubmittedAt,
                    distribution.Status))
                .ToArray());
}

public interface ITrackService
{
    Task<IReadOnlyList<TrackSummaryResponse>> GetAllAsync(
        int? artistId,
        string? genre,
        string? status,
        CancellationToken cancellationToken);
    Task<TrackDetailResponse> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<TrackDetailResponse> CreateAsync(CreateTrackRequest request, CancellationToken cancellationToken);
    Task<TrackDetailResponse> DistributeAsync(
        int id,
        DistributeTrackRequest request,
        CancellationToken cancellationToken);
    Task<TrackDetailResponse> ChangeStatusAsync(
        int id,
        ChangeTrackStatusRequest request,
        CancellationToken cancellationToken);
}

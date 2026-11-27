using Takwene.Domain.Enums;

namespace Takwene.Application.Contracts;

public sealed record ArtistResponse(int Id, string Name, string Email, string Country);

public sealed record TrackSummaryResponse(
    int Id,
    string Title,
    string ArtistName,
    string Genre,
    TrackStatus Status);

public sealed record TrackDistributionResponse(
    int DspId,
    string DspName,
    DateTimeOffset SubmittedAt,
    DistributionStatus Status);

public sealed record TrackDetailResponse(
    int Id,
    string Title,
    int ArtistId,
    string ArtistName,
    string Isrc,
    DateOnly ReleaseDate,
    string Genre,
    TrackStatus Status,
    IReadOnlyList<TrackDistributionResponse> Distributions);

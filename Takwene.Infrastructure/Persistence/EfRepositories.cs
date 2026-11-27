using Microsoft.EntityFrameworkCore;
using Takwene.Application.Abstractions;
using Takwene.Domain.Entities;
using Takwene.Domain.Enums;

namespace Takwene.Infrastructure.Persistence;

public sealed class EfRepositories(TakweneDbContext dbContext) : IArtistRepository, ITrackRepository
{
    public async Task<IReadOnlyList<Artist>> GetAllAsync(CancellationToken cancellationToken) =>
        await dbContext.Artists
            .AsNoTracking()
            .OrderBy(artist => artist.Name)
            .ToArrayAsync(cancellationToken);

    public Task<Artist?> GetByIdAsync(int id, CancellationToken cancellationToken) =>
        dbContext.Artists.FirstOrDefaultAsync(artist => artist.Id == id, cancellationToken);

    public Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken) =>
        dbContext.Artists.AnyAsync(artist => artist.Email == email, cancellationToken);

    public void Add(Artist artist) => dbContext.Artists.Add(artist);

    public async Task<IReadOnlyList<Track>> GetAllAsync(
        int? artistId,
        string? genre,
        TrackStatus? status,
        CancellationToken cancellationToken)
    {
        var query = dbContext.Tracks
            .AsNoTracking()
            .Include(track => track.Artist)
            .AsQueryable();

        if (artistId.HasValue)
        {
            query = query.Where(track => track.ArtistId == artistId);
        }

        if (!string.IsNullOrWhiteSpace(genre))
        {
            query = query.Where(track => track.Genre == genre);
        }

        if (status.HasValue)
        {
            query = query.Where(track => track.Status == status);
        }

        return await query
            .OrderBy(track => track.Title)
            .ToArrayAsync(cancellationToken);
    }

    public Task<Track?> GetDetailsAsync(int id, CancellationToken cancellationToken) =>
        dbContext.Tracks
            .Include(track => track.Artist)
            .Include(track => track.Distributions)
                .ThenInclude(distribution => distribution.Dsp)
            .FirstOrDefaultAsync(track => track.Id == id, cancellationToken);

    public Task<bool> IsrcExistsAsync(string isrc, CancellationToken cancellationToken) =>
        dbContext.Tracks.AnyAsync(track => track.Isrc == isrc, cancellationToken);

    public async Task<IReadOnlyList<int>> FindMissingDspIdsAsync(
        IReadOnlyCollection<int> dspIds,
        CancellationToken cancellationToken)
    {
        var existingIds = await dbContext.Dsps
            .Where(dsp => dspIds.Contains(dsp.Id))
            .Select(dsp => dsp.Id)
            .ToArrayAsync(cancellationToken);

        return dspIds.Except(existingIds).ToArray();
    }

    public void Add(Track track) => dbContext.Tracks.Add(track);
}

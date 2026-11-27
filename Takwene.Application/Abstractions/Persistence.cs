using Takwene.Domain.Entities;
using Takwene.Domain.Enums;

namespace Takwene.Application.Abstractions;

public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}

public interface IArtistRepository
{
    Task<IReadOnlyList<Artist>> GetAllAsync(CancellationToken cancellationToken);
    Task<Artist?> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken);
    void Add(Artist artist);
}

public interface ITrackRepository
{
    Task<IReadOnlyList<Track>> GetAllAsync(
        int? artistId,
        string? genre,
        TrackStatus? status,
        CancellationToken cancellationToken);

    Task<Track?> GetDetailsAsync(int id, CancellationToken cancellationToken);
    Task<bool> IsrcExistsAsync(string isrc, CancellationToken cancellationToken);
    Task<IReadOnlyList<int>> FindMissingDspIdsAsync(
        IReadOnlyCollection<int> dspIds,
        CancellationToken cancellationToken);
    void Add(Track track);
}

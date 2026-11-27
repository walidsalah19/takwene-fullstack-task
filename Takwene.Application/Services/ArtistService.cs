using Takwene.Application.Abstractions;
using Takwene.Application.Contracts;
using Takwene.Application.Errors;
using Takwene.Domain.Entities;

namespace Takwene.Application.Services;

public sealed class ArtistService(
    IArtistRepository artists,
    IUnitOfWork unitOfWork) : IArtistService
{
    public async Task<IReadOnlyList<ArtistResponse>> GetAllAsync(CancellationToken cancellationToken)
    {
        var records = await artists.GetAllAsync(cancellationToken);
        return records
            .Select(artist => new ArtistResponse(artist.Id, artist.Name, artist.Email, artist.Country))
            .ToArray();
    }

    public async Task<ArtistResponse> CreateAsync(
        CreateArtistRequest request,
        CancellationToken cancellationToken)
    {
        var email = request.Email.Trim();
        if (await artists.EmailExistsAsync(email, cancellationToken))
        {
            throw new ConflictException("An artist with this email already exists.");
        }

        var artist = new Artist
        {
            Name = request.Name.Trim(),
            Email = email,
            Country = request.Country.Trim()
        };
        artists.Add(artist);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new ArtistResponse(artist.Id, artist.Name, artist.Email, artist.Country);
    }
}

public interface IArtistService
{
    Task<IReadOnlyList<ArtistResponse>> GetAllAsync(CancellationToken cancellationToken);
    Task<ArtistResponse> CreateAsync(CreateArtistRequest request, CancellationToken cancellationToken);
}

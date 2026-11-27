using Takwene.Domain.Enums;
using Takwene.Domain.Exceptions;

namespace Takwene.Domain.Entities;

public sealed class Track
{
    public static Track SeedData(
        int id,
        string title,
        int artistId,
        string isrc,
        DateOnly releaseDate,
        string genre,
        TrackStatus status) =>
        new()
        {
            Id = id,
            Title = title,
            ArtistId = artistId,
            Isrc = isrc,
            ReleaseDate = releaseDate,
            Genre = genre,
            Status = status
        };

    public int Id { get; set; }
    public required string Title { get; set; }
    public int ArtistId { get; set; }
    public Artist? Artist { get; set; }
    public required string Isrc { get; set; }
    public DateOnly ReleaseDate { get; set; }
    public required string Genre { get; set; }
    public TrackStatus Status { get; private set; } = TrackStatus.Draft;
    public ICollection<TrackDistribution> Distributions { get; set; } = new List<TrackDistribution>();

    public void ChangeStatus(TrackStatus requestedStatus)
    {
        var isValidTransition =
            (Status == TrackStatus.Draft && requestedStatus == TrackStatus.Submitted)
            || (Status == TrackStatus.Submitted
                && requestedStatus == TrackStatus.Distributed
                && Distributions.Count > 0);

        if (!isValidTransition)
        {
            throw new InvalidTrackStatusTransitionException(Status, requestedStatus);
        }

        Status = requestedStatus;
    }
}

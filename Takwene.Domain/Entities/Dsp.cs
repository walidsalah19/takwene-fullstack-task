namespace Takwene.Domain.Entities;

public sealed class Dsp
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public ICollection<TrackDistribution> TrackDistributions { get; set; } = new List<TrackDistribution>();
}

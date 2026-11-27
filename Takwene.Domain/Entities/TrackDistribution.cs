using Takwene.Domain.Enums;

namespace Takwene.Domain.Entities;

public sealed class TrackDistribution
{
    public int Id { get; set; }
    public int TrackId { get; set; }
    public Track? Track { get; set; }
    public int DspId { get; set; }
    public Dsp? Dsp { get; set; }
    public DateTimeOffset SubmittedAt { get; set; }
    public DistributionStatus Status { get; set; } = DistributionStatus.Pending;
}

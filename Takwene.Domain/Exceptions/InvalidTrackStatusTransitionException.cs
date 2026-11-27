using Takwene.Domain.Enums;

namespace Takwene.Domain.Exceptions;

public sealed class InvalidTrackStatusTransitionException(TrackStatus current, TrackStatus requested)
    : Exception($"A track cannot move from {current} to {requested}.")
{
    public TrackStatus CurrentStatus { get; } = current;
    public TrackStatus RequestedStatus { get; } = requested;
}

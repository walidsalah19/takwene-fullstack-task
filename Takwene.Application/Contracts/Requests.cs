using System.ComponentModel.DataAnnotations;

namespace Takwene.Application.Contracts;

public sealed class CreateArtistRequest
{
    [Required, StringLength(120, MinimumLength = 1)]
    public string Name { get; init; } = string.Empty;

    [Required, EmailAddress, StringLength(254)]
    public string Email { get; init; } = string.Empty;

    [Required, StringLength(80, MinimumLength = 1)]
    public string Country { get; init; } = string.Empty;
}

public sealed class CreateTrackRequest
{
    [Required, StringLength(200, MinimumLength = 1)]
    public string Title { get; init; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int ArtistId { get; init; }

    [Required]
    [RegularExpression(
        @"^(?:[A-Za-z]{2}[A-Za-z0-9]{3}[0-9]{7}|[A-Za-z]{2}-[A-Za-z0-9]{3}-[0-9]{2}-[0-9]{5})$",
        ErrorMessage = "ISRC must be 12 characters (CCXXXYYNNNNN) or formatted as CC-XXX-YY-NNNNN.")]
    public string Isrc { get; init; } = string.Empty;

    public DateOnly ReleaseDate { get; init; }

    [Required, StringLength(80, MinimumLength = 1)]
    public string Genre { get; init; } = string.Empty;
}

public sealed class DistributeTrackRequest
{
    [Required, MinLength(1)]
    public List<int>? DspIds { get; init; } = [];
}

public sealed class ChangeTrackStatusRequest
{
    [Required]
    public string Status { get; init; } = string.Empty;
}

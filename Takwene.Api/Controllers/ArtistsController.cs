using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Takwene.Application.Contracts;
using Takwene.Application.Services;

namespace Takwene.Api.Controllers;

[ApiController]
[Route("api/artists")]
public sealed class ArtistsController(IArtistService artistService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<ArtistResponse>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ArtistResponse>>> GetAll(CancellationToken cancellationToken) =>
        Ok(await artistService.GetAllAsync(cancellationToken));

    [HttpPost]
    [Authorize]
    [ProducesResponseType<ArtistResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ArtistResponse>> Create(
        [FromBody] CreateArtistRequest request,
        CancellationToken cancellationToken)
    {
        var artist = await artistService.CreateAsync(request, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, artist);
    }
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Takwene.Application.Contracts;
using Takwene.Application.Services;

namespace Takwene.Api.Controllers;

[ApiController]
[Route("api/tracks")]
public sealed class TracksController(ITrackService trackService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<TrackSummaryResponse>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<TrackSummaryResponse>>> GetAll(
        [FromQuery] int? artistId,
        [FromQuery] string? genre,
        [FromQuery] string? status,
        CancellationToken cancellationToken) =>
        Ok(await trackService.GetAllAsync(artistId, genre, status, cancellationToken));

    [HttpGet("{id:int}")]
    [ProducesResponseType<TrackDetailResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TrackDetailResponse>> GetById(
        int id,
        CancellationToken cancellationToken) =>
        Ok(await trackService.GetByIdAsync(id, cancellationToken));

    [HttpPost]
    [Authorize]
    [ProducesResponseType<TrackDetailResponse>(StatusCodes.Status201Created)]
    public async Task<ActionResult<TrackDetailResponse>> Create(
        [FromBody] CreateTrackRequest request,
        CancellationToken cancellationToken)
    {
        var track = await trackService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = track.Id }, track);
    }

    [HttpPost("{id:int}/distribute")]
    [Authorize]
    [ProducesResponseType<TrackDetailResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<TrackDetailResponse>> Distribute(
        int id,
        [FromBody] DistributeTrackRequest request,
        CancellationToken cancellationToken) =>
        Ok(await trackService.DistributeAsync(id, request, cancellationToken));

    [HttpPatch("{id:int}/status")]
    [Authorize]
    [ProducesResponseType<TrackDetailResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<TrackDetailResponse>> ChangeStatus(
        int id,
        [FromBody] ChangeTrackStatusRequest request,
        CancellationToken cancellationToken) =>
        Ok(await trackService.ChangeStatusAsync(id, request, cancellationToken));
}

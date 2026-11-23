using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceHub.Application.Common.DTOs;
using ServiceHub.Application.Features.Availability.Commands;
using ServiceHub.Application.Features.Availability.Queries;

namespace ServiceHub.Api.Controllers;

/// <summary>
/// Availability controller
/// </summary>
[ApiController]
[Route("api/availability")]
public class AvailabilityController : ControllerBase
{
    private readonly IMediator _mediator;

    public AvailabilityController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Get provider's availability schedule (public)
    /// </summary>
    [HttpGet("provider/{providerId:guid}")]
    [ProducesResponseType(typeof(IReadOnlyList<AvailabilityDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetProviderAvailability(Guid providerId, CancellationToken cancellationToken)
    {
        var query = new GetProviderAvailabilityQuery(providerId);
        var result = await _mediator.Send(query, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Get available time slots for a service on a specific date (public)
    /// </summary>
    [HttpGet("slots")]
    [ProducesResponseType(typeof(AvailableSlotsDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAvailableSlots(
        [FromQuery] Guid serviceId,
        [FromQuery] DateTime date,
        CancellationToken cancellationToken)
    {
        if (serviceId == Guid.Empty)
            return BadRequest("Service ID is required");

        if (date.Date < DateTime.UtcNow.Date)
            return BadRequest("Cannot check availability for past dates");

        var query = new GetAvailableSlotsQuery(serviceId, date.Date);
        var result = await _mediator.Send(query, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Create availability (Provider only)
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Provider")]
    [ProducesResponseType(typeof(AvailabilityDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CreateAvailability(
        [FromBody] CreateAvailabilityCommand command, 
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetProviderAvailability), new { providerId = result.ProviderId }, result);
    }

    /// <summary>
    /// Update availability (Provider only - own availability)
    /// </summary>
    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Provider")]
    [ProducesResponseType(typeof(AvailabilityDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> UpdateAvailability(
        Guid id, 
        [FromBody] UpdateAvailabilityCommand command, 
        CancellationToken cancellationToken)
    {
        if (id != command.Id)
            return BadRequest("ID mismatch");

        var result = await _mediator.Send(command, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Delete availability (Provider only - own availability)
    /// </summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Provider")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteAvailability(Guid id, CancellationToken cancellationToken)
    {
        var command = new DeleteAvailabilityCommand(id);
        await _mediator.Send(command, cancellationToken);
        return NoContent();
    }
}
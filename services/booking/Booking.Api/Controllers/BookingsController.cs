using Booking.Api.Constants;
using Booking.Application.Abstractions.Authentication;
using Booking.Application.DTOs;
using Booking.Application.Handlers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Booking.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BookingsController(ICurrentUserService currentUserService, CreateDraftBookingHandler createDraftBookingHandler) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [Authorize(Roles = AuthorizationRoles.Customer)]
    public async Task<IActionResult> CreateDraftBooking([FromBody] CreateDraftBookingRequest? createDraftBookingRequest, CancellationToken  cancellationToken = default)
    {
        var userId = currentUserService.UserId;
        if (createDraftBookingRequest is null) return BadRequest("Draft request cannot be null");
        if ( userId is null) return Unauthorized("Invalid credentials.");
        var draft = await createDraftBookingHandler.CreateDraftAsync(createDraftBookingRequest, userId.Value, cancellationToken);
        
        if( draft is null) return NotFound("Hotel or room is not found.");
        
        var resourceUrl = $"/api/bookings/{draft.Id}";
        var responseBody = new
        {
            draft.Id,
            draft.Status,
            draft.TotalPrice,
            draft.Currency
        };
        return Created(resourceUrl, responseBody);
    }
}
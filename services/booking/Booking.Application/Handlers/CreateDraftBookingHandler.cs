using Booking.Application.Abstractions;
using Booking.Application.DTOs;
using BookingEntity = Booking.Domain.Entities.Booking;

namespace Booking.Application.Handlers;

public sealed class CreateDraftBookingHandler(
    IHotelsClient hotelsClient,
    IBookingRepository bookingRepository)
{
    public async Task<BookingEntity?> CreateDraftAsync(CreateDraftBookingRequest request, Guid customerId,
        CancellationToken cancellationToken = default)
    {
        var room = await hotelsClient.GetRoomByIdAsync(request.RoomId, cancellationToken);

        if (room == null) return null;

        if (request.GuestsCount > room.Capacity)
        {
            throw new ArgumentException("Exceed number of guests.", nameof(request.GuestsCount));
        }

        var createdAt = DateTimeOffset.UtcNow;

        var warsawTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Warsaw");

        var today = DateOnly.FromDateTime(
            TimeZoneInfo.ConvertTime(createdAt, warsawTimeZone).DateTime
            );

        var draft = BookingEntity.CreateDraft(customerId,
            room.HotelId,
            request.RoomId,
            request.CheckIn,
            request.CheckOut,
            request.GuestsCount,
            room.PricePerNight,
            "PLN",
            today,
            createdAt
        );
        
        await bookingRepository.AddAsync(draft, cancellationToken);
        return draft;
    }
}
using Booking.Application.DTOs;

namespace Booking.Application.Abstractions;

public interface IHotelsClient
{
    Task<RoomDetailsDto?> GetRoomByIdAsync(Guid roomId, CancellationToken cancellationToken = default);
}
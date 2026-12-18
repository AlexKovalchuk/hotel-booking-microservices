using BookingEntity = Booking.Domain.Entities.Booking;

namespace Booking.Application.Abstractions;

public interface IBookingRepository
{
    Task AddAsync(BookingEntity booking, CancellationToken cancellationToken);
}
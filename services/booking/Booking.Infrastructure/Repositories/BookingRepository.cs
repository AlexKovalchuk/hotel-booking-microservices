using Booking.Application.Abstractions;
using Booking.Infrastructure.Persistence;
using Dapper;
using BookingEntity = Booking.Domain.Entities.Booking;

namespace Booking.Infrastructure.Repositories;

public sealed class BookingRepository : IBookingRepository
{
    private readonly SqlConnectionFactory _connectionFactory;

    public BookingRepository(SqlConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }
    
    private const string InsertSql = """
                                     INSERT INTO dbo.Bookings
                                     (
                                         Id, CustomerId, HotelId, RoomId,
                                         CheckIn, CheckOut, GuestsCount,
                                         PricePerNight, TotalPrice, Currency,
                                         Status, CreatedAt, SubmittedAt, ReservationExpiresAt
                                     )
                                     VALUES
                                     (
                                         @Id, @CustomerId, @HotelId, @RoomId,
                                         @CheckIn, @CheckOut, @GuestsCount,
                                         @PricePerNight, @TotalPrice, @Currency,
                                         @Status, @CreatedAt, @SubmittedAt, @ReservationExpiresAt
                                     );
                                     """;

    public async Task AddAsync(BookingEntity booking, CancellationToken cancellationToken)
    {
        await using var connection = _connectionFactory.CreateConnection();

        await connection.OpenAsync(cancellationToken);

        var parameters = new
        {
            booking.Id,
            booking.CustomerId,
            booking.HotelId,
            booking.RoomId,
            CheckIn = booking.CheckIn.ToDateTime(TimeOnly.MinValue),
            CheckOut = booking.CheckOut.ToDateTime(TimeOnly.MinValue),
            booking.GuestsCount,
            booking.PricePerNight,
            booking.TotalPrice,
            booking.Currency,
            Status = (int)booking.Status,
            booking.CreatedAt,
            booking.SubmittedAt,
            booking.ReservationExpiresAt
        };

        var command = new CommandDefinition(InsertSql, parameters, cancellationToken: cancellationToken);

        await connection.ExecuteAsync(command);
    }
}
using Booking.Domain.Enums;

namespace Booking.Domain.Entities;

public sealed class Booking
{
    public Guid Id { get; private set; }
    public Guid CustomerId  { get; private set; }
    public Guid HotelId  { get; private set; }
    public Guid RoomId  { get; private set; }
    
    public DateOnly CheckIn  { get; private set; }
    public DateOnly CheckOut  { get; private set; }
    
    public int GuestsCount  { get; private set; }
    
    public decimal PricePerNight  { get; private set; }
    public decimal TotalPrice  { get; private set; }
    public string Currency { get; private set; } = string.Empty;
    
    public BookingStatus Status  { get; private set; }
    
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? SubmittedAt { get; private set; }
    public DateTimeOffset? ReservationExpiresAt { get; private set; }

    private Booking()
    { }

    public static Booking CreateDraft(
        Guid customerId,
        Guid hotelId,
        Guid roomId,
        DateOnly checkIn,
        DateOnly checkOut,
        int guestsCount,
        decimal pricePerNight,
        string currency,
        // ReSharper disable once ParameterOnlyUsedForPreconditionCheck.Global
        DateOnly today,
        DateTimeOffset createdAt)
    {
        if (customerId == Guid.Empty)
        {
            throw new ArgumentException("Customer id must not be empty.", nameof(customerId));
        }
        if (hotelId == Guid.Empty)
        {
            throw new ArgumentException("Hotel id must not be empty.", nameof(hotelId));
        }
        if (roomId == Guid.Empty)
        {
            throw new ArgumentException("Room id must not be empty.", nameof(roomId));
        }
        
        if (checkIn < today)
        {
            throw new ArgumentOutOfRangeException(nameof(checkIn), "Check-in dates must be today or in the future.");
        }

        if (checkOut <= checkIn)
        {
            throw new ArgumentOutOfRangeException(nameof(checkOut), "Check-out dates must be after check-in.");
        }

        if (guestsCount < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(guestsCount), "Guests count must be greater than zero.");
        }

        if (pricePerNight <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(pricePerNight), "Price per night must be greater than zero.");
        }

        if (string.IsNullOrWhiteSpace(currency) || currency.Trim().Length != 3 )
        {
            throw new ArgumentException("Currency must contain three characters.", nameof(currency));
        }
        
        int nights = checkOut.DayNumber - checkIn.DayNumber;

        Booking booking = new Booking
        {
            Id = Guid.NewGuid(),
            CustomerId =  customerId,
            Status = BookingStatus.Draft,
            HotelId = hotelId,
            RoomId = roomId,
            CheckIn = checkIn,
            CheckOut = checkOut,
            GuestsCount = guestsCount,
            PricePerNight = pricePerNight,
            Currency = currency.Trim().ToUpperInvariant(),
            CreatedAt = createdAt.ToUniversalTime(),
            TotalPrice = pricePerNight * nights,
        };

        return booking;
    }
}
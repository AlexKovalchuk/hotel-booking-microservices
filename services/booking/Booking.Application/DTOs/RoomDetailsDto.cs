namespace Booking.Application.DTOs;

public class RoomDetailsDto
{
    public Guid Id { get; set; }
    public Guid HotelId { get; set; }
    public int Capacity { get; set; }
    public decimal PricePerNight  { get; set; }
}
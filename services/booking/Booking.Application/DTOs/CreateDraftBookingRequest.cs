namespace Booking.Application.DTOs;

public class CreateDraftBookingRequest
{
    public Guid RoomId { get; set; }
    public DateOnly CheckIn { get; set; }
    public DateOnly CheckOut { get; set; }
    public int GuestsCount {  get; set; }
}
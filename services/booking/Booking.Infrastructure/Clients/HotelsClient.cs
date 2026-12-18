using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Booking.Application.Abstractions;
using Booking.Application.DTOs;

namespace Booking.Infrastructure.Clients;

public class HotelsClient(HttpClient httpClient) : IHotelsClient
{
    public async Task<RoomDetailsDto?> GetRoomByIdAsync(Guid roomId, CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.GetAsync($"api/Rooms/{roomId}", cancellationToken);
        
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }
        
        response.EnsureSuccessStatusCode();
        
        var room = await response.Content.ReadFromJsonAsync<RoomDetailsDto>(cancellationToken: cancellationToken);

        if (room == null)
        {
            throw new JsonException("Hotels API returned null instead of room details.");
        }

        return room;
    }
}
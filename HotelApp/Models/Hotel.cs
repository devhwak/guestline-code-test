namespace HotelApp.Models;

/// <summary>
/// Represents one hotel entry from hotels.json.
/// Contains ID, name, room types offered, and the physical rooms.
/// RoomTypes and Rooms are initialized to empty lists to avoid nulls.
/// </summary>
public class Hotel
{
    public string? Id { get; set; } = null!;
    public string? Name { get; set; } = null!;
    public List<RoomType> RoomTypes { get; set; } = new(); // metadata for room types
    public List<Room> Rooms { get; set; } = new(); // actual room inventory
}

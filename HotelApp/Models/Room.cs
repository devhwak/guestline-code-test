namespace HotelApp.Models;

/// <summary>
/// Represents a physical room inside a hotel
/// with a specific room type (e.g., SGL, DBL).
/// </summary>
public class Room
{
    public string RoomType { get; set; } = null!;
    public string RoomId { get; set; } = null!;
}

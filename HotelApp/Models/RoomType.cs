namespace HotelApp.Models;


/// <summary>
/// Describes characteristics of a room type inside a hotel,
/// including amenities and features.
/// Example: SGL, DBL, ....
/// </summary>
public class RoomType
{
    public string Code { get; set; } = null!;
    public string Description { get; set; } = null!;
    public List<string> Amenities { get; set; } = new();
    public List<string> Features { get; set; } = new();
}

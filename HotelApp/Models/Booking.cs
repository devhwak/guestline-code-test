using HotelApp;

namespace HotelApp.Models;

/// <summary>
/// Represents one hotel booking entry loaded from bookings.json.
/// JSON fields are nullable because deserialization may temporarily
/// set them to null before assignment.
/// ArrivalDate and DepartureDate convert the raw strings into DateTime.
/// Departure is a checkout date → non-inclusive.
/// </summary>
public class Booking
{
    public string? HotelId { get; set; }
    public string? Arrival { get; set; }
    public string? Departure { get; set; }
    public string? RoomType { get; set; }
    public string? RoomRate { get; set; }

    // Convert "yyyyMMdd" string into DateTime; if null, throw diagnostic exception
    public DateTime ArrivalDate => DateHelper.Parse(Arrival ?? throw new Exception("Arrival null"));
    public DateTime DepartureDate => DateHelper.Parse(Departure ?? throw new Exception("Departure null"));
}

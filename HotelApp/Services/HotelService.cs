using HotelApp.Models;

namespace HotelApp.Services;

/// <summary>
/// Provides hotel data lookup operations:
/// - Get hotel by ID
/// - Get total rooms by room type
/// - Check whether a room type exists
/// 
/// Decoupling this allows AvailabilityService to focus purely on logic.
/// </summary>
public class HotelService
{
    private readonly List<Hotel> _hotels;

    public HotelService(List<Hotel> hotels)
    {
        _hotels = hotels;
    }

    /// <summary>
    /// Returns the hotel object for the given ID, if it exists.
    /// </summary>
    public Hotel? GetHotel(string hotelId)
    {
        return _hotels.FirstOrDefault(h => h.Id == hotelId);
    }

    /// <summary>
    /// Counts the number of physical rooms of a given room type.
    /// </summary>
    public int GetTotalRooms(string hotelId, string roomType)
    {
        var hotel = GetHotel(hotelId);
        if (hotel == null)
            return 0;

        return hotel.Rooms.Count(r => r.RoomType == roomType);
    }

    /// <summary>
    /// Checks whether the specified room type exists in the hotel.
    /// </summary>
    public bool RoomTypeExists(string hotelId, string roomType)
    {
        var hotel = GetHotel(hotelId);
        if (hotel == null)
            return false;

        return hotel.RoomTypes.Any(rt => rt.Code == roomType);
    }
}

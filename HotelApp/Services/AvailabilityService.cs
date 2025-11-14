using HotelApp.Models;

namespace HotelApp.Services;

/// <summary>
/// Provides availability calculations for a hotel.
/// 
/// Availability = total rooms for a room type minus overlapping bookings.
/// 
/// Booking departure dates are treated as checkout days (non-inclusive),
/// and query end dates are handled the same way (non-inclusive) by Program.cs.
/// </summary>
public class AvailabilityService
{
    private readonly HotelService _hotelService;
    private readonly List<Booking> _bookings;

    public AvailabilityService(HotelService hotelService, List<Booking> bookings)
    {
        _hotelService = hotelService;
        _bookings = bookings;
    }

    /// <summary>
    /// Calculates availability for a hotel, room type, and date range.
    /// 'start' is the arrival date (inclusive).
    /// 'end' is the checkout date (exclusive), already adjusted in Program.cs.
    /// </summary>
    public int GetAvailability(string hotelId, DateTime start, DateTime end, string roomType)
    {
        Console.WriteLine($"DEBUG: Query {start:yyyy-MM-dd} → {end:yyyy-MM-dd} for {roomType}");

        int totalRooms = _hotelService.GetTotalRooms(hotelId, roomType);

        int overlapping = _bookings.Where(b =>
    {
            bool overlap = Overlaps(b.ArrivalDate, b.DepartureDate, start, end);
            Console.WriteLine($"DEBUG: Booking {b.ArrivalDate:yyyy-MM-dd} → {b.DepartureDate:yyyy-MM-dd} | Overlaps = {overlap}");
            return b.HotelId == hotelId &&
                b.RoomType == roomType &&
                overlap;
        }).Count();

        Console.WriteLine($"DEBUG: total={totalRooms}, overlapping={overlapping}");
        return totalRooms - overlapping;
    }

    /// <summary>
    /// Determines whether two date ranges overlap.
    /// All end dates are exclusive (checkout day).
    /// Overlap rule:
    ///     bookingStart < queryEnd  AND  bookingEnd > queryStart
    /// </summary>
    private bool Overlaps(DateTime aStart, DateTime aEnd, DateTime bStart, DateTime bEnd)
    {
        return aStart < bEnd && aEnd > bStart;
    }
}

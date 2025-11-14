namespace HotelApp;

/// <summary>
/// Utility class for parsing date strings used in the hotel application.
/// All dates in hotels.json and bookings.json follow the format "yyyyMMdd".
///
/// Example: "20240903" → DateTime(2024, 09, 03)
///
/// This helper ensures a single, consistent parsing method across
/// AvailabilityService, SearchService, and the Booking model.
/// </summary>
public static class DateHelper
{
    /// <summary>
    /// Parses a date string in "yyyyMMdd" format into a DateTime object.
    /// Throws a FormatException if the input is invalid.
    /// </summary>
    public static DateTime Parse(string s)
    {
        return DateTime.ParseExact(s, "yyyyMMdd", null);
    }
}

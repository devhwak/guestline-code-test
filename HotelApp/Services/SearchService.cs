using System.Text;

namespace HotelApp.Services;

/// <summary>
/// Provides multi-day availability search.
/// 
/// The service scans day-by-day for a number of future days,
/// grouping continuous periods where availability remains positive.
/// Output format:
///   (20241101-20241103, 2), (20241203-20241210, 1)
/// </summary>

public class SearchService
{
    private readonly AvailabilityService _availability;

    public SearchService(AvailabilityService availability)
    {
        _availability = availability;
    }

    /// <summary>
    /// Searches for availability for the next 'days' days.
    /// Dates passed to AvailabilityService always represent 1-night stays:
    /// d (inclusive) → d+1 (exclusive)
    /// </summary>
    public string Search(string hotelId, int days, string roomType)
    {
        DateTime today = DateTime.Today;
        DateTime endDate = today.AddDays(days);

        var results = new List<(DateTime Start, DateTime End, int Avail)>();

        DateTime? rangeStart = null;
        int currentAvail = 0;

        for (DateTime d = today; d <= endDate; d = d.AddDays(1))
        {
            int dailyAvail = _availability.GetAvailability(hotelId, d, d, roomType);

            if (dailyAvail > 0)
            {
                if (rangeStart == null)
                {
                    rangeStart = d;
                    currentAvail = dailyAvail;
                }
            }
            else
            {
                if (rangeStart != null)
                {
                    results.Add((rangeStart.Value, d.AddDays(-1), currentAvail));
                    rangeStart = null;
                }
            }
        }

        if (rangeStart != null)
        {
            results.Add((rangeStart.Value, endDate, currentAvail));
        }

        if (results.Count == 0)
            return "";

        var sb = new StringBuilder();
        foreach (var r in results)
        {
            sb.Append($"({r.Start:yyyyMMdd}-{r.End:yyyyMMdd}, {r.Avail}), ");
        }

        return sb.ToString().TrimEnd(',', ' ');
    }
}

using System.Text.Json;
using HotelApp.Models;
using HotelApp.Services;
using HotelApp;

class Program
{
    static void Main(string[] args)
    {
        string hotelsFile = "";
        string bookingsFile = "";

        for (int i = 0; i < args.Length; i++)
        {
            if (args[i] == "--hotels") hotelsFile = args[i + 1];
            if (args[i] == "--bookings") bookingsFile = args[i + 1];
        }

        var jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        var hotels = JsonSerializer.Deserialize<List<Hotel>>(
            File.ReadAllText(hotelsFile),
            jsonOptions
        ) ?? new List<Hotel>();

        var bookings = JsonSerializer.Deserialize<List<Booking>>(
            File.ReadAllText(bookingsFile),
            jsonOptions
        ) ?? new List<Booking>();

        // DEBUG – verify JSON loaded correctly
        Console.WriteLine("DEBUG: Loaded bookings:");
        foreach (var b in bookings)
        {
            Console.WriteLine($" hotelId={b.HotelId}, arrival={b.Arrival}, departure={b.Departure}, roomType={b.RoomType}");
        }

        var hotelService = new HotelService(hotels);
        var availabilityService = new AvailabilityService(hotelService, bookings);
        var searchService = new SearchService(availabilityService);

        Console.WriteLine("\nHotel Availability Application (blank line to exit)");

        while (true)
        {
            Console.Write("> ");
            string? input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
                break;

            if (input.StartsWith("Availability("))
            {
                HandleAvailability(input, availabilityService);
            }
            else if (input.StartsWith("Search("))
            {
                HandleSearch(input, searchService);
            }
            else
            {
                Console.WriteLine("Invalid command.");
            }
        }
    }

    static void HandleAvailability(string input, AvailabilityService service)
    {
        try
        {
            string inner = input.Replace("Availability(", "").Replace(")", "").Trim();
            var parts = inner.Split(",");

            if (parts.Length != 3)
            {
                Console.WriteLine("Invalid Availability format.");
                return;
            }

            string hotelId = parts[0].Trim();
            string datePart = parts[1].Trim();
            string roomType = parts[2].Trim();

            DateTime start;
            DateTime end;

            if (datePart.Contains("-"))
            {
                var range = datePart.Split("-");
                start = DateHelper.Parse(range[0].Trim());

                // FIX: end date is checkout day (non-inclusive)
                end = DateHelper.Parse(range[1].Trim()).AddDays(1);
            }
            else
            {
                start = DateHelper.Parse(datePart);
                end = start.AddDays(1);
            }

            int result = service.GetAvailability(hotelId, start, end, roomType);
            Console.WriteLine(result);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error processing Availability command.");
            Console.WriteLine("DEBUG: " + ex.Message);
        }
    }

    static void HandleSearch(string input, SearchService service)
    {
        try
        {
            string inner = input.Replace("Search(", "").Replace(")", "").Trim();
            var parts = inner.Split(",");

            string hotelId = parts[0].Trim();
            int days = int.Parse(parts[1].Trim());
            string roomType = parts[2].Trim();

            string result = service.Search(hotelId, days, roomType);
            Console.WriteLine(result);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error processing Search command.");
            Console.WriteLine("DEBUG: " + ex.Message);
        }
    }
}

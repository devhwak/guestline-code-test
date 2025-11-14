# Hotel Availability Console Application

A simple C# console application to manage hotel room availability and reservations.

## How to Build & Run

### 1. Install .NET 8

Ubuntu:
```bash
sudo apt update
sudo apt install -y dotnet-sdk-8.0
```

### 2. Build
```
donet build
```

### 3. Run
```
dotnet run --hotels hotels.json --bookings bookings.json
```

### 4. Commands
#### Availability
```
Availability(H1, 20240901, SGL)
Availability(H1, 20240901-20240903, DBL)
```

#### Search
```
Search(H1, 365, SGL)
```


### 5. Exit
Press Enter on an empty line.

---

## Assumptions
- JSON files are correctly formatted.
- Dates are in YYYYMMDD format.
- Overlapping bookings use simple date comparison.
- Overbooking allowed → availability may be negative.

---

## How I Used AI
- Used ChatGPT to generate the initial project skeleton and help refine structure.
- Manually reviewed and validated all logic.

# Car Rental System (C# / .NET 8)

Console-based car rental management system built with C# and .NET 8.

## Features

- Staff login
  - View customers and cars
  - Register customers
  - Add / remove cars
  - View transactions
  - Reset customer password
- Customer login
  - Browse cars
  - Rent / return cars
  - View rental history
  - Update password
- CSV-backed persistence via `DataFiles/` (cars, customers, staff)

## Tech

- .NET 8 (`net8.0`)
- C# console application

## How to run

### Option A: run directly

```bash
cd "Ang Ming Teck_OOPAssignment"
dotnet run --project MyApp.csproj
```

### Option B: use the build script (macOS zsh)

```bash
cd "Ang Ming Teck_OOPAssignment"
./build.sh
```

## Sample data

This project reads from:

- `DataFiles/cars.csv`
- `DataFiles/customers.csv`
- `DataFiles/staff.csv`

Example credentials from the included CSV files:

- Staff: `staff001` / `pass1234`
- Customer: `T010001` / `pass1234`

(You can edit the CSV files to add/change users.)

## Notes

- Build artifacts (`bin/`, `obj/`) are ignored by git.

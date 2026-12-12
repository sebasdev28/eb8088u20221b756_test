# American Airlines Fleet Management API

**Author:** Sebastian Becerra  
**Student code:** u20221b756

## Overview

This .NET 10 REST API manages the American Airlines fleet and flight-dispatch operations. It separates the Fleet and Flight Operations bounded contexts, uses CQRS with Cortex.Mediator, and persists aggregates to MySQL in the `american_airlines` database.

The application exposes:

| Method | Route | Description |
|---|---|---|
| `POST` | `/api/v1/flights` | Register a flight and atomically assign it to an available aircraft. |
| `GET` | `/api/v1/aircrafts` | Return the stored aircraft with calculated operational status. |

Interactive OpenAPI documentation is available at `/swagger`.

## Requirements

- .NET 10 SDK
- MySQL 8 or a compatible MySQL server
- A database user allowed to create the `american_airlines` database and tables

Set the connection string in `appsettings.json` or override it with the `ConnectionStrings__AmericanAirlines` environment variable. The default development value targets `localhost:3306` with the MySQL `root` account and an empty password; change it to match your local server.

## Run

```powershell
dotnet restore
dotnet run --project AmericanAirlines.FleetManagement.u20221b756.csproj
```

The development profile listens at `http://localhost:5080`; open `http://localhost:5080/swagger` to try the endpoints.

At startup, EF Core creates the database and tables when needed and asynchronously seeds the five aircraft from the assignment. Table and column names are generated in plural `snake_case`. Audit timestamps are maintained internally and are not included in API resources.

## Register a flight

`DepartureTime` must be UTC, no later than the current UTC time, and formatted as `yyyy-MM-dd HH:mm:ss`. `FlightStatus` must be a string.

```json
{
  "aircraftId": 1,
  "flightNumber": "AA-100",
  "passengerCount": 180,
  "flightStatus": "SCHEDULED",
  "departureTime": "2026-12-11 20:00:00"
}
```

The API returns `201 Created` with the generated flight ID. Repeating the same flight number and payload returns the existing flight without creating a duplicate; reusing that flight number with different details returns `409 Conflict`. Dispatch is rejected if the aircraft requires maintenance or is already assigned.

## Localization

Error responses support `Accept-Language: en`, `en-US`, `es`, and `es-PE`; English is the default. Spanish variants use the Spanish resource set.

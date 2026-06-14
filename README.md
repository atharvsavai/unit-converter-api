# Unit Converter API

## Description

A simple ASP.NET Core Web API for converting values between different units of measurement.

Supported categories:
- Length
- Temperature
- Weight/Mass

## How to Run

1. Clone the repository
2. Open the project folder
3. Run:

```bash
dotnet run
```

4. Open Swagger:

```
http://localhost:<port>/swagger
```

## Example Request

POST /api/Conversion

```json
{
  "value": 100,
  "fromUnit": "meter",
  "toUnit": "feet"
}
```

## Example Response

```json
{
  "value": 100,
  "fromUnit": "meter",
  "toUnit": "feet",
  "result": 328.0839895013123
}
```

## Design Decisions

- Used a service layer to handle conversion logic.
- Separated converters by category (Length, Weight, Temperature).
- Used dependency injection for maintainability.
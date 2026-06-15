# Unit Conversion API

A small ASP.NET Core (.NET 9) Web API that converts numerical values between units
of measurement — for example metres to feet, Celsius to Fahrenheit, or kilograms to
pounds.

The API ships with three categories out of the box (**length**, **mass**,
**temperature**) and is structured so that adding more units or whole new categories
is a small, localised change.

---

## Quick start

### Prerequisites

- [.NET SDK 9.0](https://dotnet.microsoft.com/download) or later.

### Run it

```bash
# from the repository root
dotnet run --project src/UnitConversion.Api
```

The API starts in the Development environment and serves **Swagger UI** at the root URL.
With the default profile that is:

- Swagger UI: <http://localhost:5103/>
- API base path: <http://localhost:5103/api/v1>

> The port comes from `src/UnitConversion.Api/Properties/launchSettings.json`.
> To pick your own, pass `--urls`, e.g. `dotnet run --project src/UnitConversion.Api --urls http://localhost:5080`.

### Try it

```bash
# 100 meters -> feet
curl -X POST http://localhost:5103/api/v1/conversions \
  -H "Content-Type: application/json" \
  -d '{ "value": 100, "from": "m", "to": "ft" }'
```

```json
{ "value": 100, "from": "m", "to": "ft", "result": 328.0839895013123, "category": "length" }
```

There is also a ready-made set of sample requests in
[`src/UnitConversion.Api/UnitConversion.Api.http`](src/UnitConversion.Api/UnitConversion.Api.http),
runnable directly from Visual Studio or the VS Code REST Client extension.

---

## API reference

### `POST /api/v1/conversions`

Convert a value from one unit to another.

Request body:

| Field   | Type   | Required | Description                                            |
| ------- | ------ | -------- | ------------------------------------------------------ |
| `value` | number | yes      | The value to convert.                                  |
| `from`  | string | yes      | Source unit — symbol, name or alias (case-insensitive).|
| `to`    | string | yes      | Target unit — symbol, name or alias (case-insensitive).|

Units can be referenced flexibly: `m`, `meter`, `metre`, and `metres` all resolve to
the same unit.

Successful response (`200 OK`):

```json
{ "value": 100, "from": "m", "to": "ft", "result": 328.0839895013123, "category": "length" }
```

Error responses use [RFC 7807 Problem Details](https://datatracker.ietf.org/doc/html/rfc7807)
with `400 Bad Request`:

- Unknown source/target unit.
- Incompatible units (e.g. converting a length to a mass).
- Invalid body (missing `value`, empty `from`/`to`).

```json
{
  "type": "urn:unit-conversion:error:IncompatibleUnits",
  "title": "Conversion failed",
  "status": 400,
  "detail": "Cannot convert from 'Meter' (length) to 'Kilogram' (mass): units belong to different categories."
}
```

### `GET /api/v1/units`

List every supported category and the units it contains — useful for discovering valid
`from`/`to` values.

### `GET /api/v1/units/{category}`

List the units within a single category (e.g. `length`). Returns `404` if the category
does not exist.

---

## Supported units

| Category      | Base unit | Units                                                            |
| ------------- | --------- | ---------------------------------------------------------------- |
| `length`      | meter     | m, km, cm, mm, mi (mile), yd (yard), ft (foot), in (inch)        |
| `mass`        | kilogram  | kg, g, mg, t (tonne), lb (pound), oz (ounce), st (stone)         |
| `temperature` | kelvin    | K, C (Celsius), F (Fahrenheit)                                   |

---

## Project structure

```
.
├── UnitConversion.sln
├── README.md
└── src/
    └── UnitConversion.Api/
        ├── Program.cs                  # Composition root: DI, Swagger, pipeline
        ├── Controllers/                # Thin HTTP layer
        │   ├── ConversionsController.cs
        │   └── UnitsController.cs
        ├── Models/                     # Request/response DTOs
        ├── Services/                   # Conversion logic (IConversionService)
        └── Domain/                     # Units, categories, and the unit catalog
            ├── Unit.cs
            ├── UnitCategory.cs
            ├── IUnitCatalog.cs
            └── InMemoryUnitCatalog.cs
```

---

## Design decisions & trade-offs

- **Conversion via a base unit.** Every category defines one base unit; each unit knows
  how to convert *to* and *from* that base. A conversion is therefore always
  `from.ToBase` then `to.FromBase`. This keeps the number of conversion rules linear in
  the number of units (one per unit) instead of quadratic (one per pair).

- **Functions, not just factors.** A unit is described by a `ToBase`/`FromBase` pair of
  functions rather than a single multiplication factor. Linear quantities (length, mass)
  use the `Unit.Linear` helper, while affine ones such as temperature — which need an
  offset, e.g. `°C → K` adds 273.15 — supply their own functions. One mechanism covers
  both without special cases in the conversion code.

- **Catalog behind an interface.** Units are currently hardcoded in
  `InMemoryUnitCatalog`, but the rest of the app only depends on the `IUnitCatalog`
  interface. The brief notes this should eventually support hundreds of units and types;
  swapping the in-memory catalog for a database- or configuration-backed one is a
  drop-in replacement that needs no changes to the conversion logic or controllers.

- **Flexible unit resolution.** Units resolve by symbol, full name, or alias
  (case-insensitive), so callers are not forced to memorise exact symbols. The catalog
  validates at startup that no key is ambiguous within a category.

- **Consistent error contract.** Both domain errors (unknown/incompatible units) and
  framework errors (validation, 404s) are returned as `ProblemDetails`, giving clients a
  single, predictable error shape.

- **Versioned routes.** Endpoints live under `/api/v1` so future breaking changes can be
  introduced under `/api/v2` without disrupting existing callers.

### Possible next steps

- Data- or database-driven catalog to reach hundreds of units.
- Automated test suite covering conversion correctness and the API contract.
- Caching/precision options and configurable rounding in the response.
- Authentication, rate limiting, and structured request logging for production use.

# ContentParser API

Universal API for parsing Base64-encoded content in CSV or internal JSON format.

## Requirements
- .NET 10 SDK

## How to run
```bash
cd ContentParser.API
dotnet run
```
Swagger UI: `https://localhost:<port>/swagger`

## Endpoint
`POST /api/v1/parse-content`

### Request
```json
{
  "type": "CSV",
  "content": "base64-encoded-string"
}
```
- `type`: `CSV` or `INTERNAL_JSON`
- `content`: Base64-encoded payload

### Response
```json
{
  "status": "Success",
  "rowsProcessed": 2,
  "data": [ ... ]
}
```

### Errors
- `400` — invalid Base64 or unparseable content
- `400` — unknown content type

## Design
- **Strategy pattern**: each parser (`CsvParser`, `JsonParser`) declares its `ContentType`. The controller selects the matching parser at runtime via injected `IEnumerable<IContentParser>`.
- Adding a new format = one new class implementing `IContentParser`, no controller changes.

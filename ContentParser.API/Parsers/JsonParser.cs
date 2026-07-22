using System.Text.Json;
using ContentParser.API.DTOs;
using ContentParser.API.Enums;

namespace ContentParser.API.Parsers;

public class JsonParser : IContentParser
{
    public ContentType Type => ContentType.InternalJson;
    public ParseResponseDto Parse(string content)
    {
        using var doc = JsonDocument.Parse(content);
        var root = doc.RootElement;

        var count = root.ValueKind == JsonValueKind.Array
            ? root.GetArrayLength()
            : 1;
        
        return new ParseResponseDto
        {
            Status = "Success",
            RowsProcessed = count,
            Data = JsonSerializer.Deserialize<object>(content)!
        };
    }
}
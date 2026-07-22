using System.Globalization;
using ContentParser.API.DTOs;
using ContentParser.API.Enums;
using CsvHelper;

namespace ContentParser.API.Parsers;

public class CsvParser : IContentParser
{
    public ContentType Type => ContentType.CSV;
    public ParseResponseDto Parse(string content)
    {
        using var reader = new StringReader(content);
        using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);

        var rows = new List<Dictionary<string, string>>();
        
        csv.Read();
        csv.ReadHeader();
        var headers = csv.HeaderRecord;

        while (csv.Read())
        {
            var row = new Dictionary<string, string>();
            foreach (var header in headers!)
            {
                row[header] = csv.GetField(header) ?? string.Empty;
            }
            rows.Add(row);
        }
        return new ParseResponseDto
        {
            Status = "Success",
            RowsProcessed = rows.Count,
            Data = rows,
        };
    }
}
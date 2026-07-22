using ContentParser.API.DTOs;
using ContentParser.API.Enums;

namespace ContentParser.API.Parsers;

public interface IContentParser
{
    ContentType Type { get; }
    ParseResponseDto Parse(string content);
}
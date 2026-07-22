using ContentParser.API.Enums;

namespace ContentParser.API.DTOs;

public class ParseRequestDto
{
   public ContentType Type { get; set; }
   public string Content { get; set; } = string.Empty;
}
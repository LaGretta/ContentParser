using ContentParser.API.DTOs;
using ContentParser.API.Parsers;
using Microsoft.AspNetCore.Mvc;

namespace ContentParser.API.Controllers;

[ApiController]
[Route("api/v1")]
public class ParseController : ControllerBase
{
    private readonly IEnumerable<IContentParser> _parsers;
    public ParseController(IEnumerable<IContentParser> parsers)
    {
        _parsers = parsers;
    }
    [HttpPost("parse-content")]
    public IActionResult ParseContent(ParseRequestDto dto)
    {
        string decoded;
        try
        {
            var bytes = Convert.FromBase64String(dto.Content);
            decoded = System.Text.Encoding.UTF8.GetString(bytes);
        }
        catch (FormatException)
        {
            return BadRequest(new { error = "Invalid Base64 content" });
        }

        var parser = _parsers.FirstOrDefault(n => n.Type == dto.Type);
        if (parser == null)
            return BadRequest(new { error = "Unknown content type" });

        try
        {
            var result = parser.Parse(decoded);
            return Ok(result);
        }
        catch (Exception)
        {
            return BadRequest(new { error = "Content could not be parsed" });
        }
    }
}
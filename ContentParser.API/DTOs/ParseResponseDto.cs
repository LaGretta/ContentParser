namespace ContentParser.API.DTOs;

public class ParseResponseDto
{
    public string Status { get; set; } = string.Empty;  
    public int RowsProcessed { get; set; }              
    public object Data { get; set; } = null!;   
}
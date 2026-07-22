using System.Text.Json.Serialization;

namespace ContentParser.API.Enums;

[JsonConverter(typeof(JsonStringEnumConverter<ContentType>))]
public enum ContentType
{
    [JsonStringEnumMemberName("CSV")]
     CSV,
     
    [JsonStringEnumMemberName("INTERNAL_JSON")]
    InternalJson
}
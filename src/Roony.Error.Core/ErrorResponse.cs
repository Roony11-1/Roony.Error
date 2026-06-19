using System.Text.Json.Serialization;

namespace Roony.Error.Core;

/// <summary>
/// Respuesta de error estándar.
/// </summary>
public class ErrorResponse
{
    [JsonPropertyName("code")]
    public string Code { get; set; }
    
    [JsonPropertyName("message")]
    public string Message { get; set; }
    
    [JsonPropertyName("timestamp")]
    public DateTime Timestamp { get; set; }
    
    [JsonPropertyName("details")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<string>? Details { get; set; }
    
    [JsonPropertyName("path")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Path { get; set; }
    
    [JsonPropertyName("traceId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? TraceId { get; set; }

    public ErrorResponse(string code, string message)
    {
        Code = code;
        Message = message;
        Timestamp = DateTime.UtcNow;
    }
}
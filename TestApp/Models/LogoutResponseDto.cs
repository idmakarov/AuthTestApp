using System.Text.Json.Serialization;

namespace TestApp.Models;

public record LogoutResponseDto(
    [property: JsonPropertyName("success")] bool Success,
    [property: JsonPropertyName("message")] string Message);
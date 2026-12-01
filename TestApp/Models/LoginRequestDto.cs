using System.Text.Json.Serialization;

namespace TestApp.Models;

public record LoginRequestDto(
    [property: JsonPropertyName("email")] string Email,
    [property: JsonPropertyName("password")] string Password);
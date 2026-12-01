using System.Text.Json.Serialization;

namespace TestApp.Models;

public record RegisterRequestDto(
    [property: JsonPropertyName("email")] string Email,
    [property: JsonPropertyName("password")] string Password,
    [property: JsonPropertyName("name")] string Name);
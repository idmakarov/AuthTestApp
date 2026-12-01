using System.Text.Json.Serialization;

namespace TestApp.Models;

public record UserDto(
    [property: JsonPropertyName("id")] string Id,
    [property: JsonPropertyName("email")] string Email,
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("avatar")] string? Avatar,
    [property: JsonPropertyName("role")] string Role);
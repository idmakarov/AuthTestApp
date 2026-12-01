using System.Text.Json.Serialization;

namespace TestApp.Models;

public record LogoutRequestDto([property: JsonPropertyName("refresh_token")] string RefreshToken);
using System;
using System.Text.Json.Serialization;

namespace TestApp.Models;

public record RegisterResponseDto(
    [property: JsonPropertyName("id")] string Id,
    [property: JsonPropertyName("email")] string Email,
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("role")] string Role,
    [property: JsonPropertyName("status")] string Status,
    [property: JsonPropertyName("created_at")] DateTime CreatedAt);
/*{
"id": "usr_mx4ihywl",
"email": "dev@example.com",
"name": "API Builder",
"role": "user",
"status": "pending_verification",
"created_at": "2026-12-01T09:46:03.381Z",
"onboarding_checklist": {
    "email_verified": false,
    "profile_completed": false,
    "mfa_enabled": false
}
}*/
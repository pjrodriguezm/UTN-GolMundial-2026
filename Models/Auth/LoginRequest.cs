using System.Text.Json.Serialization;

namespace GolMundial2026.Public.Models.Auth;

public class LoginRequest
{
    [JsonPropertyName("username")]
    public string Username { get; set; } = string.Empty;

    [JsonPropertyName("password")]
    public string Password { get; set; } = string.Empty;
}

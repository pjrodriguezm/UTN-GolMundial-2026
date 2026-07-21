using System.Text.Json.Serialization;

namespace GolMundial2026.Public.Models.Tournament;

public class GrupoDto
{
    [JsonPropertyName("codigo")]
    public string Codigo { get; set; } = string.Empty;

    [JsonPropertyName("nombre")]
    public string Nombre { get; set; } = string.Empty;
}

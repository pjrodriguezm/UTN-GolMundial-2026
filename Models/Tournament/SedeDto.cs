using System.Text.Json.Serialization;

namespace GolMundial2026.Public.Models.Tournament;

public class SedeDto
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("nombre")]
    public string Nombre { get; set; } = string.Empty;

    [JsonPropertyName("ciudad")]
    public string Ciudad { get; set; } = string.Empty;

    [JsonPropertyName("pais")]
    public string Pais { get; set; } = string.Empty;

    [JsonPropertyName("capacidadAprox")]
    public int CapacidadAprox { get; set; }
}

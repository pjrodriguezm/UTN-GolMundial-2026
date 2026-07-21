using System.Text.Json.Serialization;

namespace GolMundial2026.Public.Models.Tournament;

public class SeleccionDto
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("codigoFifa")]
    public string CodigoFifa { get; set; } = string.Empty;

    [JsonPropertyName("nombre")]
    public string Nombre { get; set; } = string.Empty;

    [JsonPropertyName("grupo")]
    public string Grupo { get; set; } = string.Empty;

    [JsonPropertyName("confederacion")]
    public string Confederacion { get; set; } = string.Empty;

    [JsonPropertyName("esAnfitrion")]
    public bool EsAnfitrion { get; set; }

    [JsonPropertyName("clasificacion")]
    public string Clasificacion { get; set; } = string.Empty;
}

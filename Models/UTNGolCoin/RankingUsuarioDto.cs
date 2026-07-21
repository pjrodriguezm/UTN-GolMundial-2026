using System.Text.Json.Serialization;

namespace GolMundial2026.Public.Models.UTNGolCoin;

public class RankingUsuarioDto
{
    [JsonPropertyName("posicion")]
    public int Posicion { get; set; }

    [JsonPropertyName("usuarioId")]
    public int UsuarioId { get; set; }

    [JsonPropertyName("username")]
    public string Username { get; set; } = string.Empty;

    [JsonPropertyName("nombre")]
    public string Nombre { get; set; } = string.Empty;

    [JsonPropertyName("saldo")]
    public decimal Saldo { get; set; } = 0m;

    [JsonPropertyName("prediccionesRealizadas")]
    public int PrediccionesRealizadas { get; set; }

    [JsonPropertyName("aciertos")]
    public int Aciertos { get; set; }

    [JsonPropertyName("porcentajeAcierto")]
    public decimal PorcentajeAcierto { get; set; } = 0m;
}

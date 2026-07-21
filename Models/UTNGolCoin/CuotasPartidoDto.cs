using System.Text.Json.Serialization;

namespace GolMundial2026.Public.Models.UTNGolCoin;

public class CuotasPartidoDto
{
    [JsonPropertyName("local")]
    public decimal Local { get; set; } = 1.80m;

    [JsonPropertyName("empate")]
    public decimal Empate { get; set; } = 3.00m;

    [JsonPropertyName("visitante")]
    public decimal Visitante { get; set; } = 2.50m;
}

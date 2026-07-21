using System.Text.Json.Serialization;
using GolMundial2026.Public.Models.Enums;

namespace GolMundial2026.Public.Models.UTNGolCoin;

public class CrearPrediccionRequest
{
    [JsonPropertyName("partidoId")]
    public int PartidoId { get; set; }

    [JsonPropertyName("resultadoPronosticado")]
    public ResultadoPronosticado ResultadoPronosticado { get; set; }

    [JsonPropertyName("monto")]
    public decimal Monto { get; set; } = 0m;
}

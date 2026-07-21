using System.Text.Json.Serialization;
using GolMundial2026.Public.Models.Enums;

namespace GolMundial2026.Public.Models.UTNGolCoin;

public class PrediccionDto
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("usuarioId")]
    public int UsuarioId { get; set; }

    [JsonPropertyName("partidoId")]
    public int PartidoId { get; set; }

    [JsonPropertyName("resultadoPronosticado")]
    public ResultadoPronosticado ResultadoPronosticado { get; set; }

    [JsonPropertyName("monto")]
    public decimal Monto { get; set; } = 0m;

    [JsonPropertyName("cuotaAplicada")]
    public decimal CuotaAplicada { get; set; } = 0m;

    [JsonPropertyName("estado")]
    public EstadoPrediccion Estado { get; set; }

    [JsonPropertyName("fechaRegistroUtc")]
    public DateTime FechaRegistroUtc { get; set; }

    [JsonPropertyName("posiblePremio")]
    public decimal PosiblePremio { get; set; } = 0m;
}

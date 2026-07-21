using System.Text.Json.Serialization;

namespace GolMundial2026.Public.Models.UTNGolCoin;

public class WalletDto
{
    [JsonPropertyName("usuarioId")]
    public int UsuarioId { get; set; }

    [JsonPropertyName("saldo")]
    public decimal Saldo { get; set; } = 0m;

    [JsonPropertyName("moneda")]
    public string Moneda { get; set; } = string.Empty;

    [JsonPropertyName("ultimaActualizacion")]
    public DateTime UltimaActualizacion { get; set; }
}

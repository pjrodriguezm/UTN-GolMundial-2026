using System.Text.Json.Serialization;

namespace GolMundial2026.Public.Models.UTNGolCoin;

public class TransaccionDto
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("usuarioId")]
    public int UsuarioId { get; set; }

    [JsonPropertyName("tipo")]
    public string Tipo { get; set; } = string.Empty;

    [JsonPropertyName("monto")]
    public decimal Monto { get; set; } = 0m;

    [JsonPropertyName("descripcion")]
    public string Descripcion { get; set; } = string.Empty;

    [JsonPropertyName("fechaHoraUtc")]
    public DateTime FechaHoraUtc { get; set; }

    [JsonPropertyName("saldoDespues")]
    public decimal SaldoDespues { get; set; } = 0m;
}

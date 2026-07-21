using System.Text.Json.Serialization;

namespace GolMundial2026.Public.Models.Enums;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum ResultadoPronosticado
{
    LOCAL,
    EMPATE,
    VISITANTE
}

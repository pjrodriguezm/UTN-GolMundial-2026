using System.Text.Json.Serialization;

namespace GolMundial2026.Public.Models.Enums;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum FaseCodigo
{
    GRUPOS,
    DIECISEISAVOS,
    OCTAVOS,
    CUARTOS,
    SEMIFINAL,
    TERCER_PUESTO,
    FINAL
}

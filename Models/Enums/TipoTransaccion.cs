using System.Text.Json.Serialization;

namespace GolMundial2026.Public.Models.Enums;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum TipoTransaccion
{
    BONO_BIENVENIDA,
    PREDICCION,
    PREMIO,
    BONO_DIARIO
}

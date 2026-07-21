using System.Text.Json.Serialization;

namespace GolMundial2026.Public.Models.Tournament;

public class PartidoDto
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("numeroPartidoFifa")]
    public int NumeroPartidoFifa { get; set; }

    [JsonPropertyName("fase")]
    public string Fase { get; set; } = string.Empty;

    [JsonPropertyName("grupo")]
    public string Grupo { get; set; } = string.Empty;

    [JsonPropertyName("seleccionLocalId")]
    public int SeleccionLocalId { get; set; }

    [JsonPropertyName("seleccionLocalCodigo")]
    public string SeleccionLocalCodigo { get; set; } = string.Empty;

    [JsonPropertyName("seleccionLocalNombre")]
    public string SeleccionLocalNombre { get; set; } = string.Empty;

    [JsonPropertyName("seleccionVisitanteId")]
    public int SeleccionVisitanteId { get; set; }

    [JsonPropertyName("seleccionVisitanteCodigo")]
    public string SeleccionVisitanteCodigo { get; set; } = string.Empty;

    [JsonPropertyName("seleccionVisitanteNombre")]
    public string SeleccionVisitanteNombre { get; set; } = string.Empty;

    [JsonPropertyName("fechaHoraUtc")]
    public DateTime FechaHoraUtc { get; set; }

    [JsonPropertyName("fechaHoraEcuador")]
    public DateTime FechaHoraEcuador { get; set; }

    [JsonPropertyName("sedeId")]
    public int SedeId { get; set; }

    [JsonPropertyName("sedeNombre")]
    public string SedeNombre { get; set; } = string.Empty;

    [JsonPropertyName("ciudad")]
    public string Ciudad { get; set; } = string.Empty;

    [JsonPropertyName("pais")]
    public string Pais { get; set; } = string.Empty;

    [JsonPropertyName("estado")]
    public string Estado { get; set; } = string.Empty;

    [JsonPropertyName("golesLocal")]
    public int? GolesLocal { get; set; }

    [JsonPropertyName("golesVisitante")]
    public int? GolesVisitante { get; set; }
}

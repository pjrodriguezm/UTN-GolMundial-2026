using System.Text.Json.Serialization;

namespace GolMundial2026.Public.Models.Tournament;

public class PosicionGrupoDto
{
    [JsonPropertyName("grupo")]
    public string Grupo { get; set; } = string.Empty;

    [JsonPropertyName("posicion")]
    public int Posicion { get; set; }

    [JsonPropertyName("seleccionId")]
    public int SeleccionId { get; set; }

    [JsonPropertyName("codigoFifa")]
    public string CodigoFifa { get; set; } = string.Empty;

    [JsonPropertyName("seleccionNombre")]
    public string SeleccionNombre { get; set; } = string.Empty;

    [JsonPropertyName("pj")]
    public int Pj { get; set; }

    [JsonPropertyName("pg")]
    public int Pg { get; set; }

    [JsonPropertyName("pe")]
    public int Pe { get; set; }

    [JsonPropertyName("pp")]
    public int Pp { get; set; }

    [JsonPropertyName("gf")]
    public int Gf { get; set; }

    [JsonPropertyName("gc")]
    public int Gc { get; set; }

    [JsonPropertyName("dg")]
    public int Dg { get; set; }

    [JsonPropertyName("pts")]
    public int Pts { get; set; }
}

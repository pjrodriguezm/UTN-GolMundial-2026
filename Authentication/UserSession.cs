using GolMundial2026.Public.Models.Auth;

namespace GolMundial2026.Public.Authentication;

public class UserSession
{
    public bool IsAuthenticated { get; set; } = false;
    public string Token { get; set; } = string.Empty;
    public int UsuarioId { get; set; } = 0;
    public string Username { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Rol { get; set; } = "INVITADO";
    public decimal SaldoActual { get; set; } = 0m;

    public static UserSession Guest()
    {
        return new UserSession
        {
            IsAuthenticated = false,
            Rol = "INVITADO"
        };
    }

    public static UserSession FromAuthResponse(AuthResponseDto response, string email = "")
    {
        return new UserSession
        {
            IsAuthenticated = true,
            Token = response.Token,
            UsuarioId = response.UsuarioId,
            Username = response.Username,
            Nombre = response.Nombre,
            Email = email,
            Rol = response.Rol,
            SaldoActual = response.SaldoActual
        };
    }
}

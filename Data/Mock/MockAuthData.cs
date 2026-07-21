using GolMundial2026.Public.Models.Auth;

namespace GolMundial2026.Public.Data.Mock;

public static class MockAuthData
{
    public static AuthResponseDto GetDemoAuthResponse()
    {
        return new AuthResponseDto
        {
            Token = "demo-token-frontend",
            UsuarioId = MockDataConstants.DemoUsuarioId,
            Username = MockDataConstants.DemoUsername,
            Nombre = MockDataConstants.DemoNombre,
            Rol = MockDataConstants.DemoRol,
            SaldoActual = 10m
        };
    }
}

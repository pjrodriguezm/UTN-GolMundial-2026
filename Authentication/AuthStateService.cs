using System;
using System.Threading.Tasks;
using GolMundial2026.Public.Data.Mock;
using GolMundial2026.Public.Models.Auth;

namespace GolMundial2026.Public.Authentication;

public class AuthStateService
{
    private UserSession currentSession = UserSession.Guest();

    public event Action? OnChange;

    public UserSession GetSession()
    {
        return currentSession;
    }

    public bool IsAuthenticated()
    {
        return currentSession.IsAuthenticated;
    }

    public bool IsInRole(string role)
    {
        return string.Equals(currentSession.Rol, role, StringComparison.OrdinalIgnoreCase);
    }

    public Task LoginAsync(AuthResponseDto response, string email = "")
    {
        currentSession = UserSession.FromAuthResponse(response, email);
        NotifyStateChanged();
        return Task.CompletedTask;
    }

    public Task LoginDemoAsync()
    {
        var demoResponse = MockAuthData.GetDemoAuthResponse();
        currentSession = UserSession.FromAuthResponse(demoResponse, "patrick.demo@golmundial.local");
        NotifyStateChanged();
        return Task.CompletedTask;
    }

    public Task LogoutAsync()
    {
        currentSession = UserSession.Guest();
        NotifyStateChanged();
        return Task.CompletedTask;
    }

    public Task UpdateSaldoAsync(decimal nuevoSaldo)
    {
        currentSession.SaldoActual = nuevoSaldo;
        NotifyStateChanged();
        return Task.CompletedTask;
    }

    public Task DescontarSaldoAsync(decimal monto)
    {
        if (monto <= 0)
        {
            return Task.CompletedTask;
        }

        currentSession.SaldoActual -= monto;

        if (currentSession.SaldoActual < 0)
        {
            currentSession.SaldoActual = 0;
        }

        NotifyStateChanged();
        return Task.CompletedTask;
    }

    private void NotifyStateChanged()
    {
        OnChange?.Invoke();
    }
}

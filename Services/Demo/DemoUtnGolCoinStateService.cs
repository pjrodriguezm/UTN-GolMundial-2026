using System;
using System.Collections.Generic;
using System.Linq;
using GolMundial2026.Public.Authentication;
using GolMundial2026.Public.Data.Mock;
using GolMundial2026.Public.Models.Tournament;
using GolMundial2026.Public.Models.UTNGolCoin;
using GolMundial2026.Public.Models.Enums;

namespace GolMundial2026.Public.Services.Demo;

/// <summary>
/// Estado en memoria del modo demo de UTNGolCoin. Se registra como
/// Singleton en Program.cs para que sobreviva a la creación de nuevos
/// circuitos/scopes al navegar entre páginas (por ejemplo, ante una
/// recarga completa de navegación), manteniendo saldo, predicciones
/// y transacciones sincronizados entre /predicciones, /billetera y
/// /historial durante toda la vida del proceso.
/// </summary>
public class DemoUtnGolCoinStateService
{
    private decimal saldoDisponible;
    private readonly List<PrediccionDto> predicciones;
    private readonly List<TransaccionDto> transacciones;

    public DemoUtnGolCoinStateService()
    {
        saldoDisponible = MockUtnGolCoinData.GetWallet().Saldo;
        predicciones = new List<PrediccionDto>();
        transacciones = MockUtnGolCoinData.GetTransacciones();
    }

    public decimal GetSaldo()
    {
        return saldoDisponible;
    }

    public WalletDto GetWallet(int usuarioId)
    {
        var walletBase = MockUtnGolCoinData.GetWallet();

        return new WalletDto
        {
            UsuarioId = usuarioId,
            Saldo = saldoDisponible,
            Moneda = walletBase.Moneda,
            UltimaActualizacion = walletBase.UltimaActualizacion
        };
    }

    public List<PrediccionDto> GetPredicciones()
    {
        return predicciones
            .OrderByDescending(p => p.FechaRegistroUtc)
            .ThenByDescending(p => p.Id)
            .ToList();
    }

    public List<TransaccionDto> GetTransacciones()
    {
        return transacciones
            .OrderByDescending(t => t.FechaHoraUtc)
            .ThenByDescending(t => t.Id)
            .ToList();
    }

    public int GetPrediccionesRealizadas()
    {
        return predicciones.Count;
    }

    public int GetPrediccionesPendientes()
    {
        return predicciones.Count(p => p.Estado == EstadoPrediccion.PENDIENTE);
    }

    public int GetPrediccionesGanadas()
    {
        return predicciones.Count(p => p.Estado == EstadoPrediccion.GANADA);
    }

    public int GetPrediccionesPerdidas()
    {
        return predicciones.Count(p => p.Estado == EstadoPrediccion.PERDIDA);
    }

    public decimal GetTotalPremios()
    {
        return transacciones
            .Where(t => t.Tipo == "PREMIO" && t.Monto > 0)
            .Sum(t => t.Monto);
    }

    public decimal GetTotalPredicciones()
    {
        return transacciones
            .Where(t => t.Tipo == "PREDICCION" && t.Monto < 0)
            .Sum(t => Math.Abs(t.Monto));
    }

    public bool HasPredictionForMatch(int partidoId, int usuarioId)
    {
        return predicciones.Any(p => p.PartidoId == partidoId && p.UsuarioId == usuarioId);
    }

    public bool TryRegisterPrediction(
        UserSession session,
        PartidoDto partido,
        ResultadoPronosticado resultado,
        decimal monto,
        decimal cuota,
        out string errorMessage)
    {
        if (!session.IsAuthenticated)
        {
            errorMessage = "Debes iniciar sesión para realizar predicciones.";
            return false;
        }

        if (partido.Estado == "FINALIZADO")
        {
            errorMessage = "No puedes predecir un partido finalizado.";
            return false;
        }

        if (monto <= 0)
        {
            errorMessage = "El monto debe ser mayor a cero.";
            return false;
        }

        if (monto > saldoDisponible)
        {
            errorMessage = "Saldo insuficiente.";
            return false;
        }

        if (HasPredictionForMatch(partido.Id, session.UsuarioId))
        {
            errorMessage = "Ya realizaste una predicción para este partido.";
            return false;
        }

        // 1. Crear PrediccionDto.
        var nuevaPrediccion = new PrediccionDto
        {
            Id = predicciones.Count + 1,
            UsuarioId = session.UsuarioId,
            PartidoId = partido.Id,
            ResultadoPronosticado = resultado,
            Monto = monto,
            CuotaAplicada = cuota,
            Estado = EstadoPrediccion.PENDIENTE,
            FechaRegistroUtc = new DateTime(2026, 6, 1, 12, 0, 0).AddMinutes(predicciones.Count + 1),
            PosiblePremio = monto * cuota
        };

        // 2. Agregarla a predicciones.
        predicciones.Add(nuevaPrediccion);

        // 3. Descontar saldoDisponible (antes de crear la transacción,
        //    para que SaldoDespues quede correcto).
        saldoDisponible -= monto;

        if (saldoDisponible < 0)
        {
            saldoDisponible = 0;
        }

        // 4. Crear TransaccionDto tipo PREDICCION.
        var nuevaTransaccion = new TransaccionDto
        {
            Id = transacciones.Count + 1,
            UsuarioId = session.UsuarioId,
            Tipo = "PREDICCION",
            Monto = -monto,
            Descripcion = $"Predicción demo registrada para {partido.SeleccionLocalNombre} vs {partido.SeleccionVisitanteNombre}",
            FechaHoraUtc = new DateTime(2026, 6, 1, 12, 0, 0).AddMinutes(transacciones.Count + 1),
            SaldoDespues = saldoDisponible
        };

        // 5. Agregarla a transacciones.
        transacciones.Add(nuevaTransaccion);

        errorMessage = string.Empty;
        return true;
    }
}

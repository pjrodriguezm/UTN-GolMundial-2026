using GolMundial2026.Public.Models.Enums;
using GolMundial2026.Public.Models.UTNGolCoin;

namespace GolMundial2026.Public.Data.Mock;

public static class MockUtnGolCoinData
{
    // ================================================================
    // WALLET
    // ================================================================
    private static readonly WalletDto _wallet = new WalletDto
    {
        UsuarioId = 1,
        Saldo = 10m,
        Moneda = "UGC",
        UltimaActualizacion = new DateTime(2026, 6, 14, 8, 0, 0, DateTimeKind.Utc)
    };

    // ================================================================
    // TRANSACCIONES
    // ================================================================
    private static readonly List<TransaccionDto> _transacciones = new List<TransaccionDto>
    {
        new TransaccionDto { Id = 1, UsuarioId = 1, Tipo = "BONO_BIENVENIDA", Monto = 10.00m,
            Descripcion = "Bono de bienvenida UTNGolCoin",
            FechaHoraUtc = new DateTime(2026, 6, 1, 9, 0, 0, DateTimeKind.Utc), SaldoDespues = 10.00m },

        new TransaccionDto { Id = 2, UsuarioId = 1, Tipo = "PREDICCION", Monto = -2.00m,
            Descripcion = "Predicción: México vs Corea del Sur",
            FechaHoraUtc = new DateTime(2026, 6, 10, 12, 0, 0, DateTimeKind.Utc), SaldoDespues = 8.00m },

        new TransaccionDto { Id = 3, UsuarioId = 1, Tipo = "PREDICCION", Monto = -1.00m,
            Descripcion = "Predicción: Canadá vs Bosnia y Herzegovina",
            FechaHoraUtc = new DateTime(2026, 6, 10, 15, 0, 0, DateTimeKind.Utc), SaldoDespues = 7.00m },

        new TransaccionDto { Id = 4, UsuarioId = 1, Tipo = "PREMIO", Monto = 3.60m,
            Descripcion = "Premio: México vs Corea del Sur",
            FechaHoraUtc = new DateTime(2026, 6, 11, 10, 0, 0, DateTimeKind.Utc), SaldoDespues = 10.60m },

        new TransaccionDto { Id = 5, UsuarioId = 1, Tipo = "PREMIO", Monto = 1.80m,
            Descripcion = "Premio: Canadá vs Bosnia y Herzegovina",
            FechaHoraUtc = new DateTime(2026, 6, 11, 11, 0, 0, DateTimeKind.Utc), SaldoDespues = 12.40m },

        new TransaccionDto { Id = 6, UsuarioId = 1, Tipo = "BONO_DIARIO", Monto = 0.50m,
            Descripcion = "Bono diario de ingreso",
            FechaHoraUtc = new DateTime(2026, 6, 12, 8, 0, 0, DateTimeKind.Utc), SaldoDespues = 12.90m },

        new TransaccionDto { Id = 7, UsuarioId = 1, Tipo = "PREDICCION", Monto = -1.50m,
            Descripcion = "Predicción: Paraguay vs Turquía",
            FechaHoraUtc = new DateTime(2026, 6, 12, 10, 0, 0, DateTimeKind.Utc), SaldoDespues = 11.40m },
    };

    // ================================================================
    // RANKING
    // ================================================================
    private static readonly List<RankingUsuarioDto> _ranking = new List<RankingUsuarioDto>
    {
        new RankingUsuarioDto { Posicion = 1,  UsuarioId = 2,  Username = "carlos_a",     Nombre = "Carlos Andrade",           Saldo = 45.20m, PrediccionesRealizadas = 20, Aciertos = 14, PorcentajeAcierto = 70.0m },
        new RankingUsuarioDto { Posicion = 2,  UsuarioId = 3,  Username = "maria_cevallos",Nombre = "María Fernanda Cevallos", Saldo = 38.75m, PrediccionesRealizadas = 18, Aciertos = 12, PorcentajeAcierto = 66.7m },
        new RankingUsuarioDto { Posicion = 3,  UsuarioId = 4,  Username = "daniel_suarez", Nombre = "Daniel Suárez",           Saldo = 35.10m, PrediccionesRealizadas = 17, Aciertos = 11, PorcentajeAcierto = 64.7m },
        new RankingUsuarioDto { Posicion = 4,  UsuarioId = 5,  Username = "andrea_paredes",Nombre = "Andrea Paredes",          Saldo = 30.00m, PrediccionesRealizadas = 15, Aciertos = 9,  PorcentajeAcierto = 60.0m },
        new RankingUsuarioDto { Posicion = 5,  UsuarioId = 6,  Username = "jonathan_ch",   Nombre = "Jonathan Chuquín",        Saldo = 27.50m, PrediccionesRealizadas = 14, Aciertos = 8,  PorcentajeAcierto = 57.1m },
        new RankingUsuarioDto { Posicion = 6,  UsuarioId = 7,  Username = "gabriela_y",    Nombre = "Gabriela Yépez",          Saldo = 22.30m, PrediccionesRealizadas = 12, Aciertos = 7,  PorcentajeAcierto = 58.3m },
        new RankingUsuarioDto { Posicion = 7,  UsuarioId = MockDataConstants.DemoUsuarioId, Username = MockDataConstants.DemoUsername, Nombre = MockDataConstants.DemoNombre, Saldo = 10.00m, PrediccionesRealizadas = 3, Aciertos = 2, PorcentajeAcierto = 66.7m },
        new RankingUsuarioDto { Posicion = 8,  UsuarioId = 8,  Username = "esteban_m",     Nombre = "Esteban Morocho",         Saldo = 9.80m,  PrediccionesRealizadas = 10, Aciertos = 4,  PorcentajeAcierto = 40.0m },
        new RankingUsuarioDto { Posicion = 9,  UsuarioId = 9,  Username = "lissette_v",    Nombre = "Lissette Vaca",           Saldo = 8.40m,  PrediccionesRealizadas = 9,  Aciertos = 3,  PorcentajeAcierto = 33.3m },
        new RankingUsuarioDto { Posicion = 10, UsuarioId = 10, Username = "miguel_e",      Nombre = "Miguel Enríquez",         Saldo = 5.20m,  PrediccionesRealizadas = 8,  Aciertos = 2,  PorcentajeAcierto = 25.0m },
    };

    // ================================================================
    // PREDICCIONES
    // ================================================================
    private static readonly List<PrediccionDto> _predicciones = new List<PrediccionDto>
    {
        new PrediccionDto { Id = 1, UsuarioId = 1, PartidoId = 1,
            ResultadoPronosticado = ResultadoPronosticado.LOCAL, Monto = 2.00m, CuotaAplicada = 1.80m,
            Estado = EstadoPrediccion.GANADA,
            FechaRegistroUtc = new DateTime(2026, 6, 10, 12, 0, 0, DateTimeKind.Utc), PosiblePremio = 3.60m },

        new PrediccionDto { Id = 2, UsuarioId = 1, PartidoId = 3,
            ResultadoPronosticado = ResultadoPronosticado.LOCAL, Monto = 1.00m, CuotaAplicada = 1.80m,
            Estado = EstadoPrediccion.GANADA,
            FechaRegistroUtc = new DateTime(2026, 6, 10, 15, 0, 0, DateTimeKind.Utc), PosiblePremio = 1.80m },

        new PrediccionDto { Id = 3, UsuarioId = 1, PartidoId = 8,
            ResultadoPronosticado = ResultadoPronosticado.EMPATE, Monto = 1.50m, CuotaAplicada = 3.00m,
            Estado = EstadoPrediccion.GANADA,
            FechaRegistroUtc = new DateTime(2026, 6, 12, 10, 0, 0, DateTimeKind.Utc), PosiblePremio = 4.50m },

        new PrediccionDto { Id = 4, UsuarioId = 1, PartidoId = 5,
            ResultadoPronosticado = ResultadoPronosticado.VISITANTE, Monto = 1.00m, CuotaAplicada = 2.50m,
            Estado = EstadoPrediccion.PERDIDA,
            FechaRegistroUtc = new DateTime(2026, 6, 11, 9, 0, 0, DateTimeKind.Utc), PosiblePremio = 2.50m },

        new PrediccionDto { Id = 5, UsuarioId = 1, PartidoId = 13,
            ResultadoPronosticado = ResultadoPronosticado.LOCAL, Monto = 2.00m, CuotaAplicada = 1.80m,
            Estado = EstadoPrediccion.PENDIENTE,
            FechaRegistroUtc = new DateTime(2026, 6, 14, 7, 0, 0, DateTimeKind.Utc), PosiblePremio = 3.60m },
    };

    // ================================================================
    // MÉTODOS PÚBLICOS
    // ================================================================
    public static WalletDto GetWallet() => _wallet;

    public static List<TransaccionDto> GetTransacciones() => _transacciones;

    public static List<RankingUsuarioDto> GetRanking() => _ranking;

    public static List<PrediccionDto> GetPredicciones() => _predicciones;

    public static CuotasPartidoDto GetCuotasPorDefecto() => new CuotasPartidoDto
    {
        Local = MockDataConstants.CuotaLocal,
        Empate = MockDataConstants.CuotaEmpate,
        Visitante = MockDataConstants.CuotaVisitante
    };
}

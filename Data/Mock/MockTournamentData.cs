using System.Linq;
using GolMundial2026.Public.Models.Tournament;

namespace GolMundial2026.Public.Data.Mock;

public static class MockTournamentData
{
    // ================================================================
    // GRUPOS
    // ================================================================
    private static readonly List<GrupoDto> _grupos = new List<GrupoDto>
    {
        new GrupoDto { Codigo = "A", Nombre = "Grupo A" },
        new GrupoDto { Codigo = "B", Nombre = "Grupo B" },
        new GrupoDto { Codigo = "C", Nombre = "Grupo C" },
        new GrupoDto { Codigo = "D", Nombre = "Grupo D" },
        new GrupoDto { Codigo = "E", Nombre = "Grupo E" },
        new GrupoDto { Codigo = "F", Nombre = "Grupo F" },
        new GrupoDto { Codigo = "G", Nombre = "Grupo G" },
        new GrupoDto { Codigo = "H", Nombre = "Grupo H" },
        new GrupoDto { Codigo = "I", Nombre = "Grupo I" },
        new GrupoDto { Codigo = "J", Nombre = "Grupo J" },
        new GrupoDto { Codigo = "K", Nombre = "Grupo K" },
        new GrupoDto { Codigo = "L", Nombre = "Grupo L" },
    };

    // ================================================================
    // SEDES
    // ================================================================
    private static readonly List<SedeDto> _sedes = new List<SedeDto>
    {
        new SedeDto { Id = 1, Nombre = "Estadio Azteca", Ciudad = "Ciudad de México", Pais = "México", CapacidadAprox = 87523 },
        new SedeDto { Id = 2, Nombre = "Estadio Akron", Ciudad = "Zapopan", Pais = "México", CapacidadAprox = 48071 },
        new SedeDto { Id = 3, Nombre = "Estadio BBVA", Ciudad = "Guadalupe", Pais = "México", CapacidadAprox = 53500 },
        new SedeDto { Id = 4, Nombre = "BMO Field", Ciudad = "Toronto", Pais = "Canadá", CapacidadAprox = 30000 },
        new SedeDto { Id = 5, Nombre = "BC Place", Ciudad = "Vancouver", Pais = "Canadá", CapacidadAprox = 54500 },
        new SedeDto { Id = 6, Nombre = "MetLife Stadium", Ciudad = "East Rutherford", Pais = "Estados Unidos", CapacidadAprox = 82500 },
        new SedeDto { Id = 7, Nombre = "SoFi Stadium", Ciudad = "Inglewood", Pais = "Estados Unidos", CapacidadAprox = 70240 },
        new SedeDto { Id = 8, Nombre = "AT&T Stadium", Ciudad = "Arlington", Pais = "Estados Unidos", CapacidadAprox = 80000 },
    };

    // ================================================================
    // SELECCIONES (48)
    // ================================================================
    private static readonly List<SeleccionDto> _selecciones = new List<SeleccionDto>
    {
        // Grupo A
        new SeleccionDto { Id = 1,  CodigoFifa = "MEX", Nombre = "México",             Grupo = "A", Confederacion = "CONCACAF", EsAnfitrion = true,  Clasificacion = "Anfitrión" },
        new SeleccionDto { Id = 2,  CodigoFifa = "KOR", Nombre = "Corea del Sur",       Grupo = "A", Confederacion = "AFC",      EsAnfitrion = false, Clasificacion = "Clasificado" },
        new SeleccionDto { Id = 3,  CodigoFifa = "RSA", Nombre = "Sudáfrica",           Grupo = "A", Confederacion = "CAF",      EsAnfitrion = false, Clasificacion = "Clasificado" },
        new SeleccionDto { Id = 4,  CodigoFifa = "CZE", Nombre = "Chequia",             Grupo = "A", Confederacion = "UEFA",     EsAnfitrion = false, Clasificacion = "Clasificado" },

        // Grupo B
        new SeleccionDto { Id = 5,  CodigoFifa = "CAN", Nombre = "Canadá",              Grupo = "B", Confederacion = "CONCACAF", EsAnfitrion = true,  Clasificacion = "Anfitrión" },
        new SeleccionDto { Id = 6,  CodigoFifa = "BIH", Nombre = "Bosnia y Herzegovina",Grupo = "B", Confederacion = "UEFA",     EsAnfitrion = false, Clasificacion = "Clasificado" },
        new SeleccionDto { Id = 7,  CodigoFifa = "QAT", Nombre = "Catar",               Grupo = "B", Confederacion = "AFC",      EsAnfitrion = false, Clasificacion = "Clasificado" },
        new SeleccionDto { Id = 8,  CodigoFifa = "SUI", Nombre = "Suiza",               Grupo = "B", Confederacion = "UEFA",     EsAnfitrion = false, Clasificacion = "Clasificado" },

        // Grupo C
        new SeleccionDto { Id = 9,  CodigoFifa = "BRA", Nombre = "Brasil",              Grupo = "C", Confederacion = "CONMEBOL", EsAnfitrion = false, Clasificacion = "Clasificado" },
        new SeleccionDto { Id = 10, CodigoFifa = "MAR", Nombre = "Marruecos",           Grupo = "C", Confederacion = "CAF",      EsAnfitrion = false, Clasificacion = "Clasificado" },
        new SeleccionDto { Id = 11, CodigoFifa = "HAI", Nombre = "Haití",               Grupo = "C", Confederacion = "CONCACAF", EsAnfitrion = false, Clasificacion = "Clasificado" },
        new SeleccionDto { Id = 12, CodigoFifa = "SCO", Nombre = "Escocia",             Grupo = "C", Confederacion = "UEFA",     EsAnfitrion = false, Clasificacion = "Clasificado" },

        // Grupo D
        new SeleccionDto { Id = 13, CodigoFifa = "USA", Nombre = "Estados Unidos",      Grupo = "D", Confederacion = "CONCACAF", EsAnfitrion = true,  Clasificacion = "Anfitrión" },
        new SeleccionDto { Id = 14, CodigoFifa = "AUS", Nombre = "Australia",           Grupo = "D", Confederacion = "AFC",      EsAnfitrion = false, Clasificacion = "Clasificado" },
        new SeleccionDto { Id = 15, CodigoFifa = "PAR", Nombre = "Paraguay",            Grupo = "D", Confederacion = "CONMEBOL", EsAnfitrion = false, Clasificacion = "Clasificado" },
        new SeleccionDto { Id = 16, CodigoFifa = "TUR", Nombre = "Turquía",             Grupo = "D", Confederacion = "UEFA",     EsAnfitrion = false, Clasificacion = "Clasificado" },

        // Grupo E
        new SeleccionDto { Id = 17, CodigoFifa = "GER", Nombre = "Alemania",            Grupo = "E", Confederacion = "UEFA",     EsAnfitrion = false, Clasificacion = "Clasificado" },
        new SeleccionDto { Id = 18, CodigoFifa = "ECU", Nombre = "Ecuador",             Grupo = "E", Confederacion = "CONMEBOL", EsAnfitrion = false, Clasificacion = "Clasificado" },
        new SeleccionDto { Id = 19, CodigoFifa = "CIV", Nombre = "Costa de Marfil",     Grupo = "E", Confederacion = "CAF",      EsAnfitrion = false, Clasificacion = "Clasificado" },
        new SeleccionDto { Id = 20, CodigoFifa = "CUW", Nombre = "Curazao",             Grupo = "E", Confederacion = "CONCACAF", EsAnfitrion = false, Clasificacion = "Clasificado" },

        // Grupo F
        new SeleccionDto { Id = 21, CodigoFifa = "NED", Nombre = "Países Bajos",        Grupo = "F", Confederacion = "UEFA",     EsAnfitrion = false, Clasificacion = "Clasificado" },
        new SeleccionDto { Id = 22, CodigoFifa = "JPN", Nombre = "Japón",               Grupo = "F", Confederacion = "AFC",      EsAnfitrion = false, Clasificacion = "Clasificado" },
        new SeleccionDto { Id = 23, CodigoFifa = "TUN", Nombre = "Túnez",               Grupo = "F", Confederacion = "CAF",      EsAnfitrion = false, Clasificacion = "Clasificado" },
        new SeleccionDto { Id = 24, CodigoFifa = "SWE", Nombre = "Suecia",              Grupo = "F", Confederacion = "UEFA",     EsAnfitrion = false, Clasificacion = "Clasificado" },

        // Grupo G
        new SeleccionDto { Id = 25, CodigoFifa = "BEL", Nombre = "Bélgica",             Grupo = "G", Confederacion = "UEFA",     EsAnfitrion = false, Clasificacion = "Clasificado" },
        new SeleccionDto { Id = 26, CodigoFifa = "IRN", Nombre = "Irán",                Grupo = "G", Confederacion = "AFC",      EsAnfitrion = false, Clasificacion = "Clasificado" },
        new SeleccionDto { Id = 27, CodigoFifa = "EGY", Nombre = "Egipto",              Grupo = "G", Confederacion = "CAF",      EsAnfitrion = false, Clasificacion = "Clasificado" },
        new SeleccionDto { Id = 28, CodigoFifa = "NZL", Nombre = "Nueva Zelanda",       Grupo = "G", Confederacion = "OFC",      EsAnfitrion = false, Clasificacion = "Clasificado" },

        // Grupo H
        new SeleccionDto { Id = 29, CodigoFifa = "ESP", Nombre = "España",              Grupo = "H", Confederacion = "UEFA",     EsAnfitrion = false, Clasificacion = "Clasificado" },
        new SeleccionDto { Id = 30, CodigoFifa = "URU", Nombre = "Uruguay",             Grupo = "H", Confederacion = "CONMEBOL", EsAnfitrion = false, Clasificacion = "Clasificado" },
        new SeleccionDto { Id = 31, CodigoFifa = "KSA", Nombre = "Arabia Saudita",      Grupo = "H", Confederacion = "AFC",      EsAnfitrion = false, Clasificacion = "Clasificado" },
        new SeleccionDto { Id = 32, CodigoFifa = "CPV", Nombre = "Cabo Verde",          Grupo = "H", Confederacion = "CAF",      EsAnfitrion = false, Clasificacion = "Clasificado" },

        // Grupo I
        new SeleccionDto { Id = 33, CodigoFifa = "FRA", Nombre = "Francia",             Grupo = "I", Confederacion = "UEFA",     EsAnfitrion = false, Clasificacion = "Clasificado" },
        new SeleccionDto { Id = 34, CodigoFifa = "SEN", Nombre = "Senegal",             Grupo = "I", Confederacion = "CAF",      EsAnfitrion = false, Clasificacion = "Clasificado" },
        new SeleccionDto { Id = 35, CodigoFifa = "NOR", Nombre = "Noruega",             Grupo = "I", Confederacion = "UEFA",     EsAnfitrion = false, Clasificacion = "Clasificado" },
        new SeleccionDto { Id = 36, CodigoFifa = "IRQ", Nombre = "Irak",                Grupo = "I", Confederacion = "AFC",      EsAnfitrion = false, Clasificacion = "Clasificado" },

        // Grupo J
        new SeleccionDto { Id = 37, CodigoFifa = "ARG", Nombre = "Argentina",           Grupo = "J", Confederacion = "CONMEBOL", EsAnfitrion = false, Clasificacion = "Clasificado" },
        new SeleccionDto { Id = 38, CodigoFifa = "AUT", Nombre = "Austria",             Grupo = "J", Confederacion = "UEFA",     EsAnfitrion = false, Clasificacion = "Clasificado" },
        new SeleccionDto { Id = 39, CodigoFifa = "ALG", Nombre = "Argelia",             Grupo = "J", Confederacion = "CAF",      EsAnfitrion = false, Clasificacion = "Clasificado" },
        new SeleccionDto { Id = 40, CodigoFifa = "JOR", Nombre = "Jordania",            Grupo = "J", Confederacion = "AFC",      EsAnfitrion = false, Clasificacion = "Clasificado" },

        // Grupo K
        new SeleccionDto { Id = 41, CodigoFifa = "POR", Nombre = "Portugal",            Grupo = "K", Confederacion = "UEFA",     EsAnfitrion = false, Clasificacion = "Clasificado" },
        new SeleccionDto { Id = 42, CodigoFifa = "COL", Nombre = "Colombia",            Grupo = "K", Confederacion = "CONMEBOL", EsAnfitrion = false, Clasificacion = "Clasificado" },
        new SeleccionDto { Id = 43, CodigoFifa = "UZB", Nombre = "Uzbekistán",          Grupo = "K", Confederacion = "AFC",      EsAnfitrion = false, Clasificacion = "Clasificado" },
        new SeleccionDto { Id = 44, CodigoFifa = "COD", Nombre = "RD Congo",            Grupo = "K", Confederacion = "CAF",      EsAnfitrion = false, Clasificacion = "Clasificado" },

        // Grupo L
        new SeleccionDto { Id = 45, CodigoFifa = "ENG", Nombre = "Inglaterra",          Grupo = "L", Confederacion = "UEFA",     EsAnfitrion = false, Clasificacion = "Clasificado" },
        new SeleccionDto { Id = 46, CodigoFifa = "CRO", Nombre = "Croacia",             Grupo = "L", Confederacion = "UEFA",     EsAnfitrion = false, Clasificacion = "Clasificado" },
        new SeleccionDto { Id = 47, CodigoFifa = "PAN", Nombre = "Panamá",              Grupo = "L", Confederacion = "CONCACAF", EsAnfitrion = false, Clasificacion = "Clasificado" },
        new SeleccionDto { Id = 48, CodigoFifa = "GHA", Nombre = "Ghana",               Grupo = "L", Confederacion = "CAF",      EsAnfitrion = false, Clasificacion = "Clasificado" },
    };

    // ================================================================
    // PARTIDOS (24 - fase de grupos)
    // ================================================================
    private static readonly List<PartidoDto> _partidos = new List<PartidoDto>
    {
        // -------- 11 de junio de 2026 (FINALIZADOS) --------
        new PartidoDto { Id = 1, NumeroPartidoFifa = 1, Fase = "GRUPOS", Grupo = "A",
            SeleccionLocalId = 1, SeleccionLocalCodigo = "MEX", SeleccionLocalNombre = "México",
            SeleccionVisitanteId = 2, SeleccionVisitanteCodigo = "KOR", SeleccionVisitanteNombre = "Corea del Sur",
            FechaHoraUtc = new DateTime(2026, 6, 11, 17, 0, 0, DateTimeKind.Utc),
            FechaHoraEcuador = new DateTime(2026, 6, 11, 12, 0, 0),
            SedeId = 1, SedeNombre = "Estadio Azteca", Ciudad = "Ciudad de México", Pais = "México",
            Estado = "FINALIZADO", GolesLocal = 2, GolesVisitante = 1 },

        new PartidoDto { Id = 2, NumeroPartidoFifa = 2, Fase = "GRUPOS", Grupo = "A",
            SeleccionLocalId = 3, SeleccionLocalCodigo = "RSA", SeleccionLocalNombre = "Sudáfrica",
            SeleccionVisitanteId = 4, SeleccionVisitanteCodigo = "CZE", SeleccionVisitanteNombre = "Chequia",
            FechaHoraUtc = new DateTime(2026, 6, 11, 20, 0, 0, DateTimeKind.Utc),
            FechaHoraEcuador = new DateTime(2026, 6, 11, 15, 0, 0),
            SedeId = 2, SedeNombre = "Estadio Akron", Ciudad = "Zapopan", Pais = "México",
            Estado = "FINALIZADO", GolesLocal = 1, GolesVisitante = 1 },

        new PartidoDto { Id = 3, NumeroPartidoFifa = 3, Fase = "GRUPOS", Grupo = "B",
            SeleccionLocalId = 5, SeleccionLocalCodigo = "CAN", SeleccionLocalNombre = "Canadá",
            SeleccionVisitanteId = 6, SeleccionVisitanteCodigo = "BIH", SeleccionVisitanteNombre = "Bosnia y Herzegovina",
            FechaHoraUtc = new DateTime(2026, 6, 11, 23, 0, 0, DateTimeKind.Utc),
            FechaHoraEcuador = new DateTime(2026, 6, 11, 18, 0, 0),
            SedeId = 4, SedeNombre = "BMO Field", Ciudad = "Toronto", Pais = "Canadá",
            Estado = "FINALIZADO", GolesLocal = 3, GolesVisitante = 0 },

        // -------- 12 de junio de 2026 (FINALIZADOS) --------
        new PartidoDto { Id = 4, NumeroPartidoFifa = 4, Fase = "GRUPOS", Grupo = "B",
            SeleccionLocalId = 7, SeleccionLocalCodigo = "QAT", SeleccionLocalNombre = "Catar",
            SeleccionVisitanteId = 8, SeleccionVisitanteCodigo = "SUI", SeleccionVisitanteNombre = "Suiza",
            FechaHoraUtc = new DateTime(2026, 6, 12, 17, 0, 0, DateTimeKind.Utc),
            FechaHoraEcuador = new DateTime(2026, 6, 12, 12, 0, 0),
            SedeId = 5, SedeNombre = "BC Place", Ciudad = "Vancouver", Pais = "Canadá",
            Estado = "FINALIZADO", GolesLocal = 0, GolesVisitante = 2 },

        new PartidoDto { Id = 5, NumeroPartidoFifa = 5, Fase = "GRUPOS", Grupo = "C",
            SeleccionLocalId = 9, SeleccionLocalCodigo = "BRA", SeleccionLocalNombre = "Brasil",
            SeleccionVisitanteId = 10, SeleccionVisitanteCodigo = "MAR", SeleccionVisitanteNombre = "Marruecos",
            FechaHoraUtc = new DateTime(2026, 6, 12, 20, 0, 0, DateTimeKind.Utc),
            FechaHoraEcuador = new DateTime(2026, 6, 12, 15, 0, 0),
            SedeId = 6, SedeNombre = "MetLife Stadium", Ciudad = "East Rutherford", Pais = "Estados Unidos",
            Estado = "FINALIZADO", GolesLocal = 2, GolesVisitante = 0 },

        new PartidoDto { Id = 6, NumeroPartidoFifa = 6, Fase = "GRUPOS", Grupo = "C",
            SeleccionLocalId = 11, SeleccionLocalCodigo = "HAI", SeleccionLocalNombre = "Haití",
            SeleccionVisitanteId = 12, SeleccionVisitanteCodigo = "SCO", SeleccionVisitanteNombre = "Escocia",
            FechaHoraUtc = new DateTime(2026, 6, 12, 23, 0, 0, DateTimeKind.Utc),
            FechaHoraEcuador = new DateTime(2026, 6, 12, 18, 0, 0),
            SedeId = 7, SedeNombre = "SoFi Stadium", Ciudad = "Inglewood", Pais = "Estados Unidos",
            Estado = "FINALIZADO", GolesLocal = 1, GolesVisitante = 1 },

        // -------- 13 de junio de 2026 (FINALIZADOS) --------
        new PartidoDto { Id = 7, NumeroPartidoFifa = 7, Fase = "GRUPOS", Grupo = "D",
            SeleccionLocalId = 13, SeleccionLocalCodigo = "USA", SeleccionLocalNombre = "Estados Unidos",
            SeleccionVisitanteId = 14, SeleccionVisitanteCodigo = "AUS", SeleccionVisitanteNombre = "Australia",
            FechaHoraUtc = new DateTime(2026, 6, 13, 17, 0, 0, DateTimeKind.Utc),
            FechaHoraEcuador = new DateTime(2026, 6, 13, 12, 0, 0),
            SedeId = 8, SedeNombre = "AT&T Stadium", Ciudad = "Arlington", Pais = "Estados Unidos",
            Estado = "FINALIZADO", GolesLocal = 3, GolesVisitante = 1 },

        new PartidoDto { Id = 8, NumeroPartidoFifa = 8, Fase = "GRUPOS", Grupo = "D",
            SeleccionLocalId = 15, SeleccionLocalCodigo = "PAR", SeleccionLocalNombre = "Paraguay",
            SeleccionVisitanteId = 16, SeleccionVisitanteCodigo = "TUR", SeleccionVisitanteNombre = "Turquía",
            FechaHoraUtc = new DateTime(2026, 6, 13, 20, 0, 0, DateTimeKind.Utc),
            FechaHoraEcuador = new DateTime(2026, 6, 13, 15, 0, 0),
            SedeId = 3, SedeNombre = "Estadio BBVA", Ciudad = "Guadalupe", Pais = "México",
            Estado = "FINALIZADO", GolesLocal = 0, GolesVisitante = 0 },

        new PartidoDto { Id = 9, NumeroPartidoFifa = 9, Fase = "GRUPOS", Grupo = "E",
            SeleccionLocalId = 17, SeleccionLocalCodigo = "GER", SeleccionLocalNombre = "Alemania",
            SeleccionVisitanteId = 18, SeleccionVisitanteCodigo = "ECU", SeleccionVisitanteNombre = "Ecuador",
            FechaHoraUtc = new DateTime(2026, 6, 13, 23, 0, 0, DateTimeKind.Utc),
            FechaHoraEcuador = new DateTime(2026, 6, 13, 18, 0, 0),
            SedeId = 1, SedeNombre = "Estadio Azteca", Ciudad = "Ciudad de México", Pais = "México",
            Estado = "FINALIZADO", GolesLocal = 2, GolesVisitante = 1 },

        new PartidoDto { Id = 10, NumeroPartidoFifa = 10, Fase = "GRUPOS", Grupo = "E",
            SeleccionLocalId = 19, SeleccionLocalCodigo = "CIV", SeleccionLocalNombre = "Costa de Marfil",
            SeleccionVisitanteId = 20, SeleccionVisitanteCodigo = "CUW", SeleccionVisitanteNombre = "Curazao",
            FechaHoraUtc = new DateTime(2026, 6, 13, 15, 0, 0, DateTimeKind.Utc),
            FechaHoraEcuador = new DateTime(2026, 6, 13, 10, 0, 0),
            SedeId = 2, SedeNombre = "Estadio Akron", Ciudad = "Zapopan", Pais = "México",
            Estado = "FINALIZADO", GolesLocal = 2, GolesVisitante = 2 },

        // -------- 14 de junio de 2026 (EN JUEGO) --------
        new PartidoDto { Id = 11, NumeroPartidoFifa = 11, Fase = "GRUPOS", Grupo = "F",
            SeleccionLocalId = 21, SeleccionLocalCodigo = "NED", SeleccionLocalNombre = "Países Bajos",
            SeleccionVisitanteId = 22, SeleccionVisitanteCodigo = "JPN", SeleccionVisitanteNombre = "Japón",
            FechaHoraUtc = new DateTime(2026, 6, 14, 18, 0, 0, DateTimeKind.Utc),
            FechaHoraEcuador = new DateTime(2026, 6, 14, 13, 0, 0),
            SedeId = 4, SedeNombre = "BMO Field", Ciudad = "Toronto", Pais = "Canadá",
            Estado = "EN_JUEGO", GolesLocal = 1, GolesVisitante = 0 },

        new PartidoDto { Id = 12, NumeroPartidoFifa = 12, Fase = "GRUPOS", Grupo = "F",
            SeleccionLocalId = 23, SeleccionLocalCodigo = "TUN", SeleccionLocalNombre = "Túnez",
            SeleccionVisitanteId = 24, SeleccionVisitanteCodigo = "SWE", SeleccionVisitanteNombre = "Suecia",
            FechaHoraUtc = new DateTime(2026, 6, 14, 18, 0, 0, DateTimeKind.Utc),
            FechaHoraEcuador = new DateTime(2026, 6, 14, 13, 0, 0),
            SedeId = 5, SedeNombre = "BC Place", Ciudad = "Vancouver", Pais = "Canadá",
            Estado = "EN_JUEGO", GolesLocal = 0, GolesVisitante = 0 },

        // -------- 14 de junio de 2026 (PROGRAMADOS, más tarde) --------
        new PartidoDto { Id = 13, NumeroPartidoFifa = 13, Fase = "GRUPOS", Grupo = "G",
            SeleccionLocalId = 25, SeleccionLocalCodigo = "BEL", SeleccionLocalNombre = "Bélgica",
            SeleccionVisitanteId = 26, SeleccionVisitanteCodigo = "IRN", SeleccionVisitanteNombre = "Irán",
            FechaHoraUtc = new DateTime(2026, 6, 14, 21, 0, 0, DateTimeKind.Utc),
            FechaHoraEcuador = new DateTime(2026, 6, 14, 16, 0, 0),
            SedeId = 6, SedeNombre = "MetLife Stadium", Ciudad = "East Rutherford", Pais = "Estados Unidos",
            Estado = "PROGRAMADO", GolesLocal = null, GolesVisitante = null },

        new PartidoDto { Id = 14, NumeroPartidoFifa = 14, Fase = "GRUPOS", Grupo = "G",
            SeleccionLocalId = 27, SeleccionLocalCodigo = "EGY", SeleccionLocalNombre = "Egipto",
            SeleccionVisitanteId = 28, SeleccionVisitanteCodigo = "NZL", SeleccionVisitanteNombre = "Nueva Zelanda",
            FechaHoraUtc = new DateTime(2026, 6, 14, 21, 0, 0, DateTimeKind.Utc),
            FechaHoraEcuador = new DateTime(2026, 6, 14, 16, 0, 0),
            SedeId = 7, SedeNombre = "SoFi Stadium", Ciudad = "Inglewood", Pais = "Estados Unidos",
            Estado = "PROGRAMADO", GolesLocal = null, GolesVisitante = null },

        // -------- 15 de junio de 2026 (PROGRAMADOS) --------
        new PartidoDto { Id = 15, NumeroPartidoFifa = 15, Fase = "GRUPOS", Grupo = "H",
            SeleccionLocalId = 29, SeleccionLocalCodigo = "ESP", SeleccionLocalNombre = "España",
            SeleccionVisitanteId = 30, SeleccionVisitanteCodigo = "URU", SeleccionVisitanteNombre = "Uruguay",
            FechaHoraUtc = new DateTime(2026, 6, 15, 17, 0, 0, DateTimeKind.Utc),
            FechaHoraEcuador = new DateTime(2026, 6, 15, 12, 0, 0),
            SedeId = 8, SedeNombre = "AT&T Stadium", Ciudad = "Arlington", Pais = "Estados Unidos",
            Estado = "PROGRAMADO", GolesLocal = null, GolesVisitante = null },

        new PartidoDto { Id = 16, NumeroPartidoFifa = 16, Fase = "GRUPOS", Grupo = "H",
            SeleccionLocalId = 31, SeleccionLocalCodigo = "KSA", SeleccionLocalNombre = "Arabia Saudita",
            SeleccionVisitanteId = 32, SeleccionVisitanteCodigo = "CPV", SeleccionVisitanteNombre = "Cabo Verde",
            FechaHoraUtc = new DateTime(2026, 6, 15, 20, 0, 0, DateTimeKind.Utc),
            FechaHoraEcuador = new DateTime(2026, 6, 15, 15, 0, 0),
            SedeId = 3, SedeNombre = "Estadio BBVA", Ciudad = "Guadalupe", Pais = "México",
            Estado = "PROGRAMADO", GolesLocal = null, GolesVisitante = null },

        new PartidoDto { Id = 17, NumeroPartidoFifa = 17, Fase = "GRUPOS", Grupo = "I",
            SeleccionLocalId = 33, SeleccionLocalCodigo = "FRA", SeleccionLocalNombre = "Francia",
            SeleccionVisitanteId = 34, SeleccionVisitanteCodigo = "SEN", SeleccionVisitanteNombre = "Senegal",
            FechaHoraUtc = new DateTime(2026, 6, 15, 23, 0, 0, DateTimeKind.Utc),
            FechaHoraEcuador = new DateTime(2026, 6, 15, 18, 0, 0),
            SedeId = 1, SedeNombre = "Estadio Azteca", Ciudad = "Ciudad de México", Pais = "México",
            Estado = "PROGRAMADO", GolesLocal = null, GolesVisitante = null },

        // -------- 16 de junio de 2026 (PROGRAMADOS) --------
        new PartidoDto { Id = 18, NumeroPartidoFifa = 18, Fase = "GRUPOS", Grupo = "I",
            SeleccionLocalId = 35, SeleccionLocalCodigo = "NOR", SeleccionLocalNombre = "Noruega",
            SeleccionVisitanteId = 36, SeleccionVisitanteCodigo = "IRQ", SeleccionVisitanteNombre = "Irak",
            FechaHoraUtc = new DateTime(2026, 6, 16, 17, 0, 0, DateTimeKind.Utc),
            FechaHoraEcuador = new DateTime(2026, 6, 16, 12, 0, 0),
            SedeId = 2, SedeNombre = "Estadio Akron", Ciudad = "Zapopan", Pais = "México",
            Estado = "PROGRAMADO", GolesLocal = null, GolesVisitante = null },

        new PartidoDto { Id = 19, NumeroPartidoFifa = 19, Fase = "GRUPOS", Grupo = "J",
            SeleccionLocalId = 37, SeleccionLocalCodigo = "ARG", SeleccionLocalNombre = "Argentina",
            SeleccionVisitanteId = 38, SeleccionVisitanteCodigo = "AUT", SeleccionVisitanteNombre = "Austria",
            FechaHoraUtc = new DateTime(2026, 6, 16, 20, 0, 0, DateTimeKind.Utc),
            FechaHoraEcuador = new DateTime(2026, 6, 16, 15, 0, 0),
            SedeId = 4, SedeNombre = "BMO Field", Ciudad = "Toronto", Pais = "Canadá",
            Estado = "PROGRAMADO", GolesLocal = null, GolesVisitante = null },

        new PartidoDto { Id = 20, NumeroPartidoFifa = 20, Fase = "GRUPOS", Grupo = "J",
            SeleccionLocalId = 39, SeleccionLocalCodigo = "ALG", SeleccionLocalNombre = "Argelia",
            SeleccionVisitanteId = 40, SeleccionVisitanteCodigo = "JOR", SeleccionVisitanteNombre = "Jordania",
            FechaHoraUtc = new DateTime(2026, 6, 16, 23, 0, 0, DateTimeKind.Utc),
            FechaHoraEcuador = new DateTime(2026, 6, 16, 18, 0, 0),
            SedeId = 5, SedeNombre = "BC Place", Ciudad = "Vancouver", Pais = "Canadá",
            Estado = "PROGRAMADO", GolesLocal = null, GolesVisitante = null },

        // -------- 17 de junio de 2026 (PROGRAMADOS) --------
        new PartidoDto { Id = 21, NumeroPartidoFifa = 21, Fase = "GRUPOS", Grupo = "K",
            SeleccionLocalId = 41, SeleccionLocalCodigo = "POR", SeleccionLocalNombre = "Portugal",
            SeleccionVisitanteId = 42, SeleccionVisitanteCodigo = "COL", SeleccionVisitanteNombre = "Colombia",
            FechaHoraUtc = new DateTime(2026, 6, 17, 17, 0, 0, DateTimeKind.Utc),
            FechaHoraEcuador = new DateTime(2026, 6, 17, 12, 0, 0),
            SedeId = 6, SedeNombre = "MetLife Stadium", Ciudad = "East Rutherford", Pais = "Estados Unidos",
            Estado = "PROGRAMADO", GolesLocal = null, GolesVisitante = null },

        new PartidoDto { Id = 22, NumeroPartidoFifa = 22, Fase = "GRUPOS", Grupo = "K",
            SeleccionLocalId = 43, SeleccionLocalCodigo = "UZB", SeleccionLocalNombre = "Uzbekistán",
            SeleccionVisitanteId = 44, SeleccionVisitanteCodigo = "COD", SeleccionVisitanteNombre = "RD Congo",
            FechaHoraUtc = new DateTime(2026, 6, 17, 20, 0, 0, DateTimeKind.Utc),
            FechaHoraEcuador = new DateTime(2026, 6, 17, 15, 0, 0),
            SedeId = 7, SedeNombre = "SoFi Stadium", Ciudad = "Inglewood", Pais = "Estados Unidos",
            Estado = "PROGRAMADO", GolesLocal = null, GolesVisitante = null },

        new PartidoDto { Id = 23, NumeroPartidoFifa = 23, Fase = "GRUPOS", Grupo = "L",
            SeleccionLocalId = 45, SeleccionLocalCodigo = "ENG", SeleccionLocalNombre = "Inglaterra",
            SeleccionVisitanteId = 46, SeleccionVisitanteCodigo = "CRO", SeleccionVisitanteNombre = "Croacia",
            FechaHoraUtc = new DateTime(2026, 6, 17, 23, 0, 0, DateTimeKind.Utc),
            FechaHoraEcuador = new DateTime(2026, 6, 17, 18, 0, 0),
            SedeId = 8, SedeNombre = "AT&T Stadium", Ciudad = "Arlington", Pais = "Estados Unidos",
            Estado = "PROGRAMADO", GolesLocal = null, GolesVisitante = null },

        // -------- 18 de junio de 2026 (PROGRAMADO) --------
        new PartidoDto { Id = 24, NumeroPartidoFifa = 24, Fase = "GRUPOS", Grupo = "L",
            SeleccionLocalId = 47, SeleccionLocalCodigo = "PAN", SeleccionLocalNombre = "Panamá",
            SeleccionVisitanteId = 48, SeleccionVisitanteCodigo = "GHA", SeleccionVisitanteNombre = "Ghana",
            FechaHoraUtc = new DateTime(2026, 6, 18, 17, 0, 0, DateTimeKind.Utc),
            FechaHoraEcuador = new DateTime(2026, 6, 18, 12, 0, 0),
            SedeId = 3, SedeNombre = "Estadio BBVA", Ciudad = "Guadalupe", Pais = "México",
            Estado = "PROGRAMADO", GolesLocal = null, GolesVisitante = null },
    };

    // ================================================================
    // POSICIONES (12 grupos x 4 selecciones)
    // ================================================================
    private static readonly List<PosicionGrupoDto> _posiciones = new List<PosicionGrupoDto>
    {
        // Grupo A (MEX 2-1 KOR, RSA 1-1 CZE)
        new PosicionGrupoDto { Grupo = "A", Posicion = 1, SeleccionId = 1,  CodigoFifa = "MEX", SeleccionNombre = "México",         Pj = 1, Pg = 1, Pe = 0, Pp = 0, Gf = 2, Gc = 1, Dg = 1,  Pts = 3 },
        new PosicionGrupoDto { Grupo = "A", Posicion = 2, SeleccionId = 3,  CodigoFifa = "RSA", SeleccionNombre = "Sudáfrica",       Pj = 1, Pg = 0, Pe = 1, Pp = 0, Gf = 1, Gc = 1, Dg = 0,  Pts = 1 },
        new PosicionGrupoDto { Grupo = "A", Posicion = 3, SeleccionId = 4,  CodigoFifa = "CZE", SeleccionNombre = "Chequia",         Pj = 1, Pg = 0, Pe = 1, Pp = 0, Gf = 1, Gc = 1, Dg = 0,  Pts = 1 },
        new PosicionGrupoDto { Grupo = "A", Posicion = 4, SeleccionId = 2,  CodigoFifa = "KOR", SeleccionNombre = "Corea del Sur",   Pj = 1, Pg = 0, Pe = 0, Pp = 1, Gf = 1, Gc = 2, Dg = -1, Pts = 0 },

        // Grupo B (CAN 3-0 BIH, QAT 0-2 SUI)
        new PosicionGrupoDto { Grupo = "B", Posicion = 1, SeleccionId = 5,  CodigoFifa = "CAN", SeleccionNombre = "Canadá",          Pj = 1, Pg = 1, Pe = 0, Pp = 0, Gf = 3, Gc = 0, Dg = 3,  Pts = 3 },
        new PosicionGrupoDto { Grupo = "B", Posicion = 2, SeleccionId = 8,  CodigoFifa = "SUI", SeleccionNombre = "Suiza",           Pj = 1, Pg = 1, Pe = 0, Pp = 0, Gf = 2, Gc = 0, Dg = 2,  Pts = 3 },
        new PosicionGrupoDto { Grupo = "B", Posicion = 3, SeleccionId = 7,  CodigoFifa = "QAT", SeleccionNombre = "Catar",           Pj = 1, Pg = 0, Pe = 0, Pp = 1, Gf = 0, Gc = 2, Dg = -2, Pts = 0 },
        new PosicionGrupoDto { Grupo = "B", Posicion = 4, SeleccionId = 6,  CodigoFifa = "BIH", SeleccionNombre = "Bosnia y Herzegovina", Pj = 1, Pg = 0, Pe = 0, Pp = 1, Gf = 0, Gc = 3, Dg = -3, Pts = 0 },

        // Grupo C (BRA 2-0 MAR, HAI 1-1 SCO)
        new PosicionGrupoDto { Grupo = "C", Posicion = 1, SeleccionId = 9,  CodigoFifa = "BRA", SeleccionNombre = "Brasil",          Pj = 1, Pg = 1, Pe = 0, Pp = 0, Gf = 2, Gc = 0, Dg = 2,  Pts = 3 },
        new PosicionGrupoDto { Grupo = "C", Posicion = 2, SeleccionId = 11, CodigoFifa = "HAI", SeleccionNombre = "Haití",           Pj = 1, Pg = 0, Pe = 1, Pp = 0, Gf = 1, Gc = 1, Dg = 0,  Pts = 1 },
        new PosicionGrupoDto { Grupo = "C", Posicion = 3, SeleccionId = 12, CodigoFifa = "SCO", SeleccionNombre = "Escocia",         Pj = 1, Pg = 0, Pe = 1, Pp = 0, Gf = 1, Gc = 1, Dg = 0,  Pts = 1 },
        new PosicionGrupoDto { Grupo = "C", Posicion = 4, SeleccionId = 10, CodigoFifa = "MAR", SeleccionNombre = "Marruecos",       Pj = 1, Pg = 0, Pe = 0, Pp = 1, Gf = 0, Gc = 2, Dg = -2, Pts = 0 },

        // Grupo D (USA 3-1 AUS, PAR 0-0 TUR)
        new PosicionGrupoDto { Grupo = "D", Posicion = 1, SeleccionId = 13, CodigoFifa = "USA", SeleccionNombre = "Estados Unidos",  Pj = 1, Pg = 1, Pe = 0, Pp = 0, Gf = 3, Gc = 1, Dg = 2,  Pts = 3 },
        new PosicionGrupoDto { Grupo = "D", Posicion = 2, SeleccionId = 15, CodigoFifa = "PAR", SeleccionNombre = "Paraguay",        Pj = 1, Pg = 0, Pe = 1, Pp = 0, Gf = 0, Gc = 0, Dg = 0,  Pts = 1 },
        new PosicionGrupoDto { Grupo = "D", Posicion = 3, SeleccionId = 16, CodigoFifa = "TUR", SeleccionNombre = "Turquía",         Pj = 1, Pg = 0, Pe = 1, Pp = 0, Gf = 0, Gc = 0, Dg = 0,  Pts = 1 },
        new PosicionGrupoDto { Grupo = "D", Posicion = 4, SeleccionId = 14, CodigoFifa = "AUS", SeleccionNombre = "Australia",       Pj = 1, Pg = 0, Pe = 0, Pp = 1, Gf = 1, Gc = 3, Dg = -2, Pts = 0 },

        // Grupo E (GER 2-1 ECU, CIV 2-2 CUW)
        new PosicionGrupoDto { Grupo = "E", Posicion = 1, SeleccionId = 17, CodigoFifa = "GER", SeleccionNombre = "Alemania",        Pj = 1, Pg = 1, Pe = 0, Pp = 0, Gf = 2, Gc = 1, Dg = 1,  Pts = 3 },
        new PosicionGrupoDto { Grupo = "E", Posicion = 2, SeleccionId = 19, CodigoFifa = "CIV", SeleccionNombre = "Costa de Marfil", Pj = 1, Pg = 0, Pe = 1, Pp = 0, Gf = 2, Gc = 2, Dg = 0,  Pts = 1 },
        new PosicionGrupoDto { Grupo = "E", Posicion = 3, SeleccionId = 20, CodigoFifa = "CUW", SeleccionNombre = "Curazao",         Pj = 1, Pg = 0, Pe = 1, Pp = 0, Gf = 2, Gc = 2, Dg = 0,  Pts = 1 },
        new PosicionGrupoDto { Grupo = "E", Posicion = 4, SeleccionId = 18, CodigoFifa = "ECU", SeleccionNombre = "Ecuador",         Pj = 1, Pg = 0, Pe = 0, Pp = 1, Gf = 1, Gc = 2, Dg = -1, Pts = 0 },

        // Grupo F (partidos en juego, aún sin cerrar)
        new PosicionGrupoDto { Grupo = "F", Posicion = 1, SeleccionId = 21, CodigoFifa = "NED", SeleccionNombre = "Países Bajos",    Pj = 0, Pg = 0, Pe = 0, Pp = 0, Gf = 0, Gc = 0, Dg = 0, Pts = 0 },
        new PosicionGrupoDto { Grupo = "F", Posicion = 2, SeleccionId = 22, CodigoFifa = "JPN", SeleccionNombre = "Japón",           Pj = 0, Pg = 0, Pe = 0, Pp = 0, Gf = 0, Gc = 0, Dg = 0, Pts = 0 },
        new PosicionGrupoDto { Grupo = "F", Posicion = 3, SeleccionId = 23, CodigoFifa = "TUN", SeleccionNombre = "Túnez",           Pj = 0, Pg = 0, Pe = 0, Pp = 0, Gf = 0, Gc = 0, Dg = 0, Pts = 0 },
        new PosicionGrupoDto { Grupo = "F", Posicion = 4, SeleccionId = 24, CodigoFifa = "SWE", SeleccionNombre = "Suecia",          Pj = 0, Pg = 0, Pe = 0, Pp = 0, Gf = 0, Gc = 0, Dg = 0, Pts = 0 },

        // Grupo G (partidos aún no jugados)
        new PosicionGrupoDto { Grupo = "G", Posicion = 1, SeleccionId = 25, CodigoFifa = "BEL", SeleccionNombre = "Bélgica",         Pj = 0, Pg = 0, Pe = 0, Pp = 0, Gf = 0, Gc = 0, Dg = 0, Pts = 0 },
        new PosicionGrupoDto { Grupo = "G", Posicion = 2, SeleccionId = 26, CodigoFifa = "IRN", SeleccionNombre = "Irán",            Pj = 0, Pg = 0, Pe = 0, Pp = 0, Gf = 0, Gc = 0, Dg = 0, Pts = 0 },
        new PosicionGrupoDto { Grupo = "G", Posicion = 3, SeleccionId = 27, CodigoFifa = "EGY", SeleccionNombre = "Egipto",          Pj = 0, Pg = 0, Pe = 0, Pp = 0, Gf = 0, Gc = 0, Dg = 0, Pts = 0 },
        new PosicionGrupoDto { Grupo = "G", Posicion = 4, SeleccionId = 28, CodigoFifa = "NZL", SeleccionNombre = "Nueva Zelanda",   Pj = 0, Pg = 0, Pe = 0, Pp = 0, Gf = 0, Gc = 0, Dg = 0, Pts = 0 },

        // Grupo H
        new PosicionGrupoDto { Grupo = "H", Posicion = 1, SeleccionId = 29, CodigoFifa = "ESP", SeleccionNombre = "España",          Pj = 0, Pg = 0, Pe = 0, Pp = 0, Gf = 0, Gc = 0, Dg = 0, Pts = 0 },
        new PosicionGrupoDto { Grupo = "H", Posicion = 2, SeleccionId = 30, CodigoFifa = "URU", SeleccionNombre = "Uruguay",         Pj = 0, Pg = 0, Pe = 0, Pp = 0, Gf = 0, Gc = 0, Dg = 0, Pts = 0 },
        new PosicionGrupoDto { Grupo = "H", Posicion = 3, SeleccionId = 31, CodigoFifa = "KSA", SeleccionNombre = "Arabia Saudita",  Pj = 0, Pg = 0, Pe = 0, Pp = 0, Gf = 0, Gc = 0, Dg = 0, Pts = 0 },
        new PosicionGrupoDto { Grupo = "H", Posicion = 4, SeleccionId = 32, CodigoFifa = "CPV", SeleccionNombre = "Cabo Verde",      Pj = 0, Pg = 0, Pe = 0, Pp = 0, Gf = 0, Gc = 0, Dg = 0, Pts = 0 },

        // Grupo I
        new PosicionGrupoDto { Grupo = "I", Posicion = 1, SeleccionId = 33, CodigoFifa = "FRA", SeleccionNombre = "Francia",         Pj = 0, Pg = 0, Pe = 0, Pp = 0, Gf = 0, Gc = 0, Dg = 0, Pts = 0 },
        new PosicionGrupoDto { Grupo = "I", Posicion = 2, SeleccionId = 34, CodigoFifa = "SEN", SeleccionNombre = "Senegal",         Pj = 0, Pg = 0, Pe = 0, Pp = 0, Gf = 0, Gc = 0, Dg = 0, Pts = 0 },
        new PosicionGrupoDto { Grupo = "I", Posicion = 3, SeleccionId = 35, CodigoFifa = "NOR", SeleccionNombre = "Noruega",         Pj = 0, Pg = 0, Pe = 0, Pp = 0, Gf = 0, Gc = 0, Dg = 0, Pts = 0 },
        new PosicionGrupoDto { Grupo = "I", Posicion = 4, SeleccionId = 36, CodigoFifa = "IRQ", SeleccionNombre = "Irak",            Pj = 0, Pg = 0, Pe = 0, Pp = 0, Gf = 0, Gc = 0, Dg = 0, Pts = 0 },

        // Grupo J
        new PosicionGrupoDto { Grupo = "J", Posicion = 1, SeleccionId = 37, CodigoFifa = "ARG", SeleccionNombre = "Argentina",       Pj = 0, Pg = 0, Pe = 0, Pp = 0, Gf = 0, Gc = 0, Dg = 0, Pts = 0 },
        new PosicionGrupoDto { Grupo = "J", Posicion = 2, SeleccionId = 38, CodigoFifa = "AUT", SeleccionNombre = "Austria",         Pj = 0, Pg = 0, Pe = 0, Pp = 0, Gf = 0, Gc = 0, Dg = 0, Pts = 0 },
        new PosicionGrupoDto { Grupo = "J", Posicion = 3, SeleccionId = 39, CodigoFifa = "ALG", SeleccionNombre = "Argelia",         Pj = 0, Pg = 0, Pe = 0, Pp = 0, Gf = 0, Gc = 0, Dg = 0, Pts = 0 },
        new PosicionGrupoDto { Grupo = "J", Posicion = 4, SeleccionId = 40, CodigoFifa = "JOR", SeleccionNombre = "Jordania",        Pj = 0, Pg = 0, Pe = 0, Pp = 0, Gf = 0, Gc = 0, Dg = 0, Pts = 0 },

        // Grupo K
        new PosicionGrupoDto { Grupo = "K", Posicion = 1, SeleccionId = 41, CodigoFifa = "POR", SeleccionNombre = "Portugal",        Pj = 0, Pg = 0, Pe = 0, Pp = 0, Gf = 0, Gc = 0, Dg = 0, Pts = 0 },
        new PosicionGrupoDto { Grupo = "K", Posicion = 2, SeleccionId = 42, CodigoFifa = "COL", SeleccionNombre = "Colombia",        Pj = 0, Pg = 0, Pe = 0, Pp = 0, Gf = 0, Gc = 0, Dg = 0, Pts = 0 },
        new PosicionGrupoDto { Grupo = "K", Posicion = 3, SeleccionId = 43, CodigoFifa = "UZB", SeleccionNombre = "Uzbekistán",      Pj = 0, Pg = 0, Pe = 0, Pp = 0, Gf = 0, Gc = 0, Dg = 0, Pts = 0 },
        new PosicionGrupoDto { Grupo = "K", Posicion = 4, SeleccionId = 44, CodigoFifa = "COD", SeleccionNombre = "RD Congo",        Pj = 0, Pg = 0, Pe = 0, Pp = 0, Gf = 0, Gc = 0, Dg = 0, Pts = 0 },

        // Grupo L
        new PosicionGrupoDto { Grupo = "L", Posicion = 1, SeleccionId = 45, CodigoFifa = "ENG", SeleccionNombre = "Inglaterra",      Pj = 0, Pg = 0, Pe = 0, Pp = 0, Gf = 0, Gc = 0, Dg = 0, Pts = 0 },
        new PosicionGrupoDto { Grupo = "L", Posicion = 2, SeleccionId = 46, CodigoFifa = "CRO", SeleccionNombre = "Croacia",         Pj = 0, Pg = 0, Pe = 0, Pp = 0, Gf = 0, Gc = 0, Dg = 0, Pts = 0 },
        new PosicionGrupoDto { Grupo = "L", Posicion = 3, SeleccionId = 47, CodigoFifa = "PAN", SeleccionNombre = "Panamá",          Pj = 0, Pg = 0, Pe = 0, Pp = 0, Gf = 0, Gc = 0, Dg = 0, Pts = 0 },
        new PosicionGrupoDto { Grupo = "L", Posicion = 4, SeleccionId = 48, CodigoFifa = "GHA", SeleccionNombre = "Ghana",           Pj = 0, Pg = 0, Pe = 0, Pp = 0, Gf = 0, Gc = 0, Dg = 0, Pts = 0 },
    };

    // ================================================================
    // ESTADÍSTICAS POR SELECCIÓN (coherentes con las posiciones)
    // ================================================================
    private static readonly List<EstadisticaSeleccionDto> _estadisticas =
        _posiciones.Select(p => new EstadisticaSeleccionDto
        {
            SeleccionId = p.SeleccionId,
            CodigoFifa = p.CodigoFifa,
            SeleccionNombre = p.SeleccionNombre,
            Grupo = p.Grupo,
            Pj = p.Pj,
            Pg = p.Pg,
            Pe = p.Pe,
            Pp = p.Pp,
            Gf = p.Gf,
            Gc = p.Gc,
            Dg = p.Dg,
            Pts = p.Pts
        }).ToList();

    // ================================================================
    // MÉTODOS PÚBLICOS
    // ================================================================
    public static List<GrupoDto> GetGrupos() => _grupos;

    public static List<SedeDto> GetSedes() => _sedes;

    public static List<SeleccionDto> GetSelecciones() => _selecciones;

    public static List<PartidoDto> GetPartidos() => _partidos;

    public static List<PosicionGrupoDto> GetPosiciones() => _posiciones;

    public static List<EstadisticaSeleccionDto> GetEstadisticasSelecciones() => _estadisticas;

    public static PartidoDto? GetPartidoById(int id) =>
        _partidos.FirstOrDefault(p => p.Id == id);

    public static SeleccionDto? GetSeleccionById(int id) =>
        _selecciones.FirstOrDefault(s => s.Id == id);
}

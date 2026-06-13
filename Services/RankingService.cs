using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using QuinielaApp.Data;
using QuinielaApp.Models;

namespace QuinielaApp.Services
{
    /// <summary>
    /// DTO para mostrar la información del ranking
    /// </summary>
    public class RankingDto
    {
        public int Posicion { get; set; }
        public string UsuarioId { get; set; }
        public string NombreUsuario { get; set; }
        public int PuntosTotales { get; set; }
        public int PronosticosRealizados { get; set; }
        public int AciertosExactos { get; set; }
        public int AciertosResultado { get; set; }
        public int Fallos { get; set; }
        public double PorcentajeAcierto { get; set; }
    }

    /// <summary>
    /// Servicio para generar rankings y estadísticas de quinielas
    /// </summary>
    public class RankingService
    {
        private readonly ApplicationDbContext _context;

        public RankingService(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Genera el ranking ordenado por puntos (de mayor a menor) para una quiniela específica
        /// Consulta LINQ que:
        /// - Obtiene todos los usuarios participantes de la quiniela
        /// - Ordena por puntos totales (descendente)
        /// - Calcula el porcentaje de acierto
        /// - Asigna posiciones
        /// </summary>
        public async Task<List<RankingDto>> ObtenerRankingQuinielaAsync(int quinielaId)
        {
            var ranking = await _context.QuinielaUsuarios
                .Where(qu => qu.QuinielaId == quinielaId)
                .Include(qu => qu.Usuario)
                .OrderByDescending(qu => qu.PuntosTotales)
                .ThenByDescending(qu => qu.AciertosExactos)
                .ThenByDescending(qu => qu.AciertosResultado)
                .Select((qu, index) => new RankingDto
                {
                    Posicion = index + 1,
                    UsuarioId = qu.UsuarioId,
                    NombreUsuario = qu.Usuario.Nombre,
                    PuntosTotales = qu.PuntosTotales,
                    PronosticosRealizados = qu.PronosticosRealizados,
                    AciertosExactos = qu.AciertosExactos,
                    AciertosResultado = qu.AciertosResultado,
                    Fallos = qu.Fallos,
                    PorcentajeAcierto = CalcularPorcentajeAcierto(
                        qu.PronosticosRealizados,
                        qu.AciertosExactos,
                        qu.AciertosResultado)
                })
                .ToListAsync();

            return ranking;
        }

        /// <summary>
        /// Genera un ranking filtrado por periodo de tiempo
        /// </summary>
        public async Task<List<RankingDto>> ObtenerRankingPorPeriodoAsync(
            int quinielaId,
            DateTime fechaInicio,
            DateTime fechaFin)
        {
            var ranking = await _context.QuinielaUsuarios
                .Where(qu =>
                    qu.QuinielaId == quinielaId &&
                    qu.FechaInscripcion >= fechaInicio &&
                    qu.FechaInscripcion <= fechaFin)
                .Include(qu => qu.Usuario)
                .OrderByDescending(qu => qu.PuntosTotales)
                .ThenByDescending(qu => qu.AciertosExactos)
                .ThenByDescending(qu => qu.AciertosResultado)
                .Select((qu, index) => new RankingDto
                {
                    Posicion = index + 1,
                    UsuarioId = qu.UsuarioId,
                    NombreUsuario = qu.Usuario.Nombre,
                    PuntosTotales = qu.PuntosTotales,
                    PronosticosRealizados = qu.PronosticosRealizados,
                    AciertosExactos = qu.AciertosExactos,
                    AciertosResultado = qu.AciertosResultado,
                    Fallos = qu.Fallos,
                    PorcentajeAcierto = CalcularPorcentajeAcierto(
                        qu.PronosticosRealizados,
                        qu.AciertosExactos,
                        qu.AciertosResultado)
                })
                .ToListAsync();

            return ranking;
        }

        /// <summary>
        /// Obtiene los top N usuarios de una quiniela
        /// </summary>
        public async Task<List<RankingDto>> ObtenerTopUsuariosAsync(int quinielaId, int cantidad = 10)
        {
            var ranking = await ObtenerRankingQuinielaAsync(quinielaId);
            return ranking.Take(cantidad).ToList();
        }

        /// <summary>
        /// Obtiene la posición de un usuario específico en una quiniela
        /// </summary>
        public async Task<RankingDto> ObtenerPosicionUsuarioAsync(string usuarioId, int quinielaId)
        {
            var ranking = await ObtenerRankingQuinielaAsync(quinielaId);
            return ranking.FirstOrDefault(r => r.UsuarioId == usuarioId);
        }

        /// <summary>
        /// Obtiene estadísticas globales de una quiniela
        /// </summary>
        public async Task<EstadisticasQuinielaDto> ObtenerEstadisticasQuinielaAsync(int quinielaId)
        {
            var participaciones = await _context.QuinielaUsuarios
                .Where(qu => qu.QuinielaId == quinielaId)
                .ToListAsync();

            if (!participaciones.Any())
                return new EstadisticasQuinielaDto();

            var totalPronosticos = participaciones.Sum(p => p.PronosticosRealizados);
            var totalAciertos = participaciones.Sum(p => p.AciertosExactos + p.AciertosResultado);

            return new EstadisticasQuinielaDto
            {
                TotalParticipantes = participaciones.Count,
                TotalPronosticos = totalPronosticos,
                TotalAciertos = totalAciertos,
                TotalFallos = participaciones.Sum(p => p.Fallos),
                PromedioAciertos = totalPronosticos > 0 ? (double)totalAciertos / totalPronosticos : 0,
                PuntajePromedio = participaciones.Average(p => p.PuntosTotales),
                PuntajeMaximo = participaciones.Max(p => p.PuntosTotales),
                PuntajeMinimo = participaciones.Min(p => p.PuntosTotales)
            };
        }

        /// <summary>
        /// Actualiza la posición actual en la base de datos (para caché/performance)
        /// </summary>
        public async Task ActualizarPosicionesRankingAsync(int quinielaId)
        {
            var ranking = await ObtenerRankingQuinielaAsync(quinielaId);

            foreach (var item in ranking)
            {
                var participacion = await _context.QuinielaUsuarios
                    .FirstOrDefaultAsync(qu =>
                        qu.QuinielaId == quinielaId &&
                        qu.UsuarioId == item.UsuarioId);

                if (participacion != null)
                {
                    participacion.PosicionActual = item.Posicion;
                }
            }

            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Calcula el porcentaje de acierto de un usuario
        /// </summary>
        private static double CalcularPorcentajeAcierto(
            int pronosticosRealizados,
            int aciertosExactos,
            int aciertosResultado)
        {
            if (pronosticosRealizados == 0)
                return 0;

            var totalAciertos = aciertosExactos + aciertosResultado;
            return Math.Round((double)totalAciertos / pronosticosRealizados * 100, 2);
        }
    }

    /// <summary>
    /// DTO para estadísticas generales de una quiniela
    /// </summary>
    public class EstadisticasQuinielaDto
    {
        public int TotalParticipantes { get; set; }
        public int TotalPronosticos { get; set; }
        public int TotalAciertos { get; set; }
        public int TotalFallos { get; set; }
        public double PromedioAciertos { get; set; }
        public double PuntajePromedio { get; set; }
        public int PuntajeMaximo { get; set; }
        public int PuntajeMinimo { get; set; }
    }
}

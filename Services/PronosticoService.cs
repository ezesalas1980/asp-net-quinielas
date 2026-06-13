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
    /// Servicio para gestionar pronósticos y el cálculo de puntos
    /// </summary>
    public class PronosticoService
    {
        private readonly ApplicationDbContext _context;

        public PronosticoService(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Crea un nuevo pronóstico para un usuario en un partido específico
        /// </summary>
        public async Task<Pronostico> CrearPronosticoAsync(
            string usuarioId,
            int partidoId,
            int golesLocalPronosticado,
            int golesVisitantePronosticado)
        {
            var usuario = await _context.Usuarios.FindAsync(usuarioId);
            if (usuario == null)
                throw new ArgumentException("Usuario no encontrado");

            var partido = await _context.Partidos
                .Include(p => p.Quiniela)
                .FirstOrDefaultAsync(p => p.Id == partidoId);
            
            if (partido == null)
                throw new ArgumentException("Partido no encontrado");

            // Validar que el pronóstico se realiza antes del partido
            if (DateTime.UtcNow >= partido.Fecha)
                throw new InvalidOperationException("No se pueden realizar pronósticos después de la fecha del partido");

            var pronostico = new Pronostico
            {
                UsuarioId = usuarioId,
                PartidoId = partidoId,
                GolesLocalPronosticado = golesLocalPronosticado,
                GolesVisitantePronosticado = golesVisitantePronosticado,
                FechaPronostico = DateTime.UtcNow
            };

            if (!pronostico.EsValido())
                throw new InvalidOperationException("El pronóstico contiene datos inválidos");

            _context.Pronosticos.Add(pronostico);
            await _context.SaveChangesAsync();

            return pronostico;
        }

        /// <summary>
        /// Evalúa todos los pronósticos de un partido después de que este ha finalizado
        /// </summary>
        public async Task EvaluarPronosticosPartidoAsync(int partidoId)
        {
            var partido = await _context.Partidos
                .Include(p => p.Pronosticos)
                .FirstOrDefaultAsync(p => p.Id == partidoId);

            if (partido == null)
                throw new ArgumentException("Partido no encontrado");

            if (partido.Estado != EstadoPartido.Jugado)
                throw new InvalidOperationException("Solo se pueden evaluar pronósticos de partidos jugados");

            foreach (var pronostico in partido.Pronosticos)
            {
                pronostico.EvaluarPronostico();
            }

            await _context.SaveChangesAsync();

            // Actualizar estadísticas de los usuarios
            await ActualizarEstadisticasUsuariosAsync(partido);
        }

        /// <summary>
        /// Evalúa todos los pronósticos pendientes de una quiniela
        /// </summary>
        public async Task EvaluarPronosticosQuinielaAsync(int quinielaId)
        {
            var quiniela = await _context.Quinielas
                .Include(q => q.Partidos)
                .ThenInclude(p => p.Pronosticos)
                .FirstOrDefaultAsync(q => q.Id == quinielaId);

            if (quiniela == null)
                throw new ArgumentException("Quiniela no encontrada");

            var partidosJugados = quiniela.Partidos.Where(p => p.Estado == EstadoPartido.Jugado);

            foreach (var partido in partidosJugados)
            {
                foreach (var pronostico in partido.Pronosticos.Where(p => !p.EstaEvaluado))
                {
                    pronostico.EvaluarPronostico();
                }
            }

            await _context.SaveChangesAsync();

            // Actualizar estadísticas
            await ActualizarEstadisticasQuinielaAsync(quinielaId);
        }

        /// <summary>
        /// Actualiza las estadísticas de los usuarios para un partido específico
        /// </summary>
        private async Task ActualizarEstadisticasUsuariosAsync(Partido partido)
        {
            var pronosticos = await _context.Pronosticos
                .Where(p => p.PartidoId == partido.Id && p.EstaEvaluado)
                .ToListAsync();

            foreach (var pronostico in pronosticos)
            {
                var participacion = await _context.QuinielaUsuarios
                    .FirstOrDefaultAsync(qu =>
                        qu.UsuarioId == pronostico.UsuarioId &&
                        qu.QuinielaId == partido.QuinielaId);

                if (participacion != null)
                {
                    participacion.PuntosTotales += pronostico.PuntosObtenidos;
                    participacion.PronosticosRealizados++;

                    if (pronostico.PuntosObtenidos == 3)
                        participacion.AciertosExactos++;
                    else if (pronostico.PuntosObtenidos == 1)
                        participacion.AciertosResultado++;
                    else
                        participacion.Fallos++;
                }
            }

            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Actualiza las estadísticas de todos los usuarios en una quiniela
        /// </summary>
        private async Task ActualizarEstadisticasQuinielaAsync(int quinielaId)
        {
            var participaciones = await _context.QuinielaUsuarios
                .Where(qu => qu.QuinielaId == quinielaId)
                .ToListAsync();

            foreach (var participacion in participaciones)
            {
                var pronosticos = await _context.Pronosticos
                    .Where(p => p.UsuarioId == participacion.UsuarioId &&
                                p.Partido.QuinielaId == quinielaId &&
                                p.EstaEvaluado)
                    .ToListAsync();

                participacion.PuntosTotales = pronosticos.Sum(p => p.PuntosObtenidos);
                participacion.PronosticosRealizados = pronosticos.Count();
                participacion.AciertosExactos = pronosticos.Count(p => p.PuntosObtenidos == 3);
                participacion.AciertosResultado = pronosticos.Count(p => p.PuntosObtenidos == 1);
                participacion.Fallos = pronosticos.Count(p => p.PuntosObtenidos == 0);
            }

            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Obtiene el pronóstico de un usuario para un partido específico
        /// </summary>
        public async Task<Pronostico> ObtenerPronosticoAsync(string usuarioId, int partidoId)
        {
            return await _context.Pronosticos
                .Include(p => p.Partido)
                .Include(p => p.Usuario)
                .FirstOrDefaultAsync(p =>
                    p.UsuarioId == usuarioId &&
                    p.PartidoId == partidoId);
        }

        /// <summary>
        /// Obtiene todos los pronósticos de un usuario en una quiniela específica
        /// </summary>
        public async Task<List<Pronostico>> ObtenerPronosticosUsuarioQuinielaAsync(
            string usuarioId,
            int quinielaId)
        {
            return await _context.Pronosticos
                .Include(p => p.Partido)
                .Include(p => p.Usuario)
                .Where(p =>
                    p.UsuarioId == usuarioId &&
                    p.Partido.QuinielaId == quinielaId)
                .ToListAsync();
        }
    }
}

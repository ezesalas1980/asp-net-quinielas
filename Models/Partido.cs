using System;
using System.Collections.Generic;

namespace QuinielaApp.Models
{
    /// <summary>
    /// Representa un partido de fútbol en el sistema de quinielas
    /// </summary>
    public class Partido
    {
        public int Id { get; set; }

        /// <summary>
        /// Equipo que juega en casa
        /// </summary>
        public string EquipoLocal { get; set; }

        /// <summary>
        /// Equipo que juega como visitante
        /// </summary>
        public string EquipoVisitante { get; set; }

        /// <summary>
        /// Goles anotados por el equipo local
        /// </summary>
        public int? GolesLocal { get; set; }

        /// <summary>
        /// Goles anotados por el equipo visitante
        /// </summary>
        public int? GolesVisitante { get; set; }

        /// <summary>
        /// Fecha y hora programada del partido
        /// </summary>
        public DateTime Fecha { get; set; }

        /// <summary>
        /// Estado del partido: Pendiente, Jugado
        /// </summary>
        public EstadoPartido Estado { get; set; } = EstadoPartido.Pendiente;

        /// <summary>
        /// Relación con la quiniela a la que pertenece
        /// </summary>
        public int QuinielaId { get; set; }
        public Quiniela Quiniela { get; set; }

        /// <summary>
        /// Pronósticos realizados para este partido
        /// </summary>
        public ICollection<Pronostico> Pronosticos { get; set; } = new List<Pronostico>();

        /// <summary>
        /// Calcula el resultado del partido (Victoria Local, Empate o Victoria Visitante)
        /// </summary>
        public ResultadoPartido? ObtenerResultado()
        {
            if (!GolesLocal.HasValue || !GolesVisitante.HasValue)
                return null;

            if (GolesLocal > GolesVisitante)
                return ResultadoPartido.VictoriaLocal;
            else if (GolesLocal < GolesVisitante)
                return ResultadoPartido.VictoriaVisitante;
            else
                return ResultadoPartido.Empate;
        }

        /// <summary>
        /// Valida que el partido tenga datos válidos
        /// </summary>
        public bool EsValido()
        {
            return !string.IsNullOrWhiteSpace(EquipoLocal) &&
                   !string.IsNullOrWhiteSpace(EquipoVisitante) &&
                   EquipoLocal != EquipoVisitante &&
                   Fecha > DateTime.Now;
        }
    }

    /// <summary>
    /// Estados posibles de un partido
    /// </summary>
    public enum EstadoPartido
    {
        Pendiente = 0,
        Jugado = 1,
        Suspendido = 2,
        Aplazado = 3
    }

    /// <summary>
    /// Posibles resultados de un partido
    /// </summary>
    public enum ResultadoPartido
    {
        VictoriaLocal = 1,
        Empate = 0,
        VictoriaVisitante = 2
    }
}

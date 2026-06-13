using System;
using System.Collections.Generic;

namespace QuinielaApp.Models
{
    /// <summary>
    /// Representa una quiniela: agrupación de partidos y usuarios participantes
    /// </summary>
    public class Quiniela
    {
        public int Id { get; set; }

        /// <summary>
        /// Nombre descriptivo de la quiniela
        /// </summary>
        public string Nombre { get; set; }

        /// <summary>
        /// Descripción detallada de la quiniela
        /// </summary>
        public string Descripcion { get; set; }

        /// <summary>
        /// Fecha de inicio de la quiniela
        /// </summary>
        public DateTime FechaInicio { get; set; }

        /// <summary>
        /// Fecha de finalización de la quiniela
        /// </summary>
        public DateTime FechaFin { get; set; }

        /// <summary>
        /// Estado de la quiniela
        /// </summary>
        public EstadoQuiniela Estado { get; set; } = EstadoQuiniela.Activa;

        /// <summary>
        /// Partidos que integran esta quiniela
        /// </summary>
        public ICollection<Partido> Partidos { get; set; } = new List<Partido>();

        /// <summary>
        /// Usuarios participantes en esta quiniela
        /// </summary>
        public ICollection<QuinielaUsuario> UsuariosParticipantes { get; set; } = new List<QuinielaUsuario>();

        /// <summary>
        /// Valida que la quiniela tenga datos válidos
        /// </summary>
        public bool EsValida()
        {
            return !string.IsNullOrWhiteSpace(Nombre) &&
                   FechaInicio < FechaFin &&
                   FechaInicio > DateTime.Now;
        }

        /// <summary>
        /// Obtiene el número de partidos en la quiniela
        /// </summary>
        public int ObtenerTotalPartidos()
        {
            return Partidos.Count;
        }

        /// <summary>
        /// Obtiene el número de usuarios participantes
        /// </summary>
        public int ObtenerTotalParticipantes()
        {
            return UsuariosParticipantes.Count;
        }
    }

    /// <summary>
    /// Estados posibles de una quiniela
    /// </summary>
    public enum EstadoQuiniela
    {
        Pendiente = 0,
        Activa = 1,
        Finalizada = 2,
        Cancelada = 3
    }
}

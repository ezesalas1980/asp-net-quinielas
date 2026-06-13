using System;

namespace QuinielaApp.Models
{
    /// <summary>
    /// Tabla de unión que representa la relación entre un Usuario y una Quiniela
    /// Permite rastrear la participación de un usuario en una quiniela específica
    /// </summary>
    public class QuinielaUsuario
    {
        public int Id { get; set; }

        /// <summary>
        /// Identificador de la quiniela
        /// </summary>
        public int QuinielaId { get; set; }
        public Quiniela Quiniela { get; set; }

        /// <summary>
        /// Identificador del usuario participante
        /// </summary>
        public string UsuarioId { get; set; }
        public Usuario Usuario { get; set; }

        /// <summary>
        /// Fecha de inscripción del usuario en la quiniela
        /// </summary>
        public DateTime FechaInscripcion { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Posición actual del usuario en el ranking de la quiniela
        /// </summary>
        public int? PosicionActual { get; set; }

        /// <summary>
        /// Puntos totales acumulados en esta quiniela
        /// </summary>
        public int PuntosTotales { get; set; } = 0;

        /// <summary>
        /// Número de pronósticos realizados en esta quiniela
        /// </summary>
        public int PronosticosRealizados { get; set; } = 0;

        /// <summary>
        /// Número de aciertos exactos
        /// </summary>
        public int AciertosExactos { get; set; } = 0;

        /// <summary>
        /// Número de aciertos de resultado (ganador o empate)
        /// </summary>
        public int AciertosResultado { get; set; } = 0;

        /// <summary>
        /// Número de fallos en pronósticos
        /// </summary>
        public int Fallos { get; set; } = 0;
    }
}

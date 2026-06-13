using System.Collections.Generic;

namespace QuinielaApp.Models
{
    /// <summary>
    /// Representa un usuario participante en las quinielas
    /// </summary>
    public class Usuario
    {
        public string Id { get; set; }

        public string Nombre { get; set; }

        public string Email { get; set; }

        /// <summary>
        /// Pronósticos realizados por el usuario
        /// </summary>
        public ICollection<Pronostico> Pronosticos { get; set; } = new List<Pronostico>();

        /// <summary>
        /// Quinielas en las que participa
        /// </summary>
        public ICollection<QuinielaUsuario> QuinielasParticipantes { get; set; } = new List<QuinielaUsuario>();
    }
}

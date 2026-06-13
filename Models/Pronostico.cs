using System;

namespace QuinielaApp.Models
{
    /// <summary>
    /// Representa el pronóstico de un usuario para un partido específico
    /// </summary>
    public class Pronostico
    {
        public int Id { get; set; }

        /// <summary>
        /// Identificador del usuario que realiza el pronóstico
        /// </summary>
        public string UsuarioId { get; set; }
        public Usuario Usuario { get; set; }

        /// <summary>
        /// Identificador del partido para el cual se realiza el pronóstico
        /// </summary>
        public int PartidoId { get; set; }
        public Partido Partido { get; set; }

        /// <summary>
        /// Goles pronosticados para el equipo local
        /// </summary>
        public int GolesLocalPronosticado { get; set; }

        /// <summary>
        /// Goles pronosticados para el equipo visitante
        /// </summary>
        public int GolesVisitantePronosticado { get; set; }

        /// <summary>
        /// Puntos obtenidos en base al resultado final del partido
        /// </summary>
        public int PuntosObtenidos { get; set; } = 0;

        /// <summary>
        /// Fecha y hora en que se realizó el pronóstico
        /// </summary>
        public DateTime FechaPronostico { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Indica si el pronóstico ya ha sido evaluado
        /// </summary>
        public bool EstaEvaluado { get; set; } = false;

        /// <summary>
        /// Calcula los puntos obtenidos en este pronóstico.
        /// Reglas de puntuación:
        /// - 3 puntos: Resultado exacto (goles locales y visitantes correctos)
        /// - 1 punto: Acertó el ganador o empate (resultado correcto)
        /// - 0 puntos: Falló el pronóstico
        /// </summary>
        /// <returns>Número de puntos obtenidos</returns>
        public int CalcularPuntos()
        {
            // Verificar que el partido ha sido jugado
            if (Partido.Estado != EstadoPartido.Jugado || 
                !Partido.GolesLocal.HasValue || 
                !Partido.GolesVisitante.HasValue)
            {
                return 0;
            }

            // Verificar resultado exacto (3 puntos)
            if (Partido.GolesLocal == GolesLocalPronosticado && 
                Partido.GolesVisitante == GolesVisitantePronosticado)
            {
                return 3;
            }

            // Verificar si acertó el resultado (1 punto)
            var resultadoReal = Partido.ObtenerResultado();
            var resultadoPronosticado = ObtenerResultadoPronosticado();

            if (resultadoReal == resultadoPronosticado)
            {
                return 1;
            }

            // No acertó
            return 0;
        }

        /// <summary>
        /// Obtiene el resultado pronosticado (Victoria Local, Empate o Victoria Visitante)
        /// </summary>
        private ResultadoPartido ObtenerResultadoPronosticado()
        {
            if (GolesLocalPronosticado > GolesVisitantePronosticado)
                return ResultadoPartido.VictoriaLocal;
            else if (GolesLocalPronosticado < GolesVisitantePronosticado)
                return ResultadoPartido.VictoriaVisitante;
            else
                return ResultadoPartido.Empate;
        }

        /// <summary>
        /// Evalúa el pronóstico y actualiza los puntos obtenidos
        /// </summary>
        public void EvaluarPronostico()
        {
            if (!EstaEvaluado && Partido.Estado == EstadoPartido.Jugado)
            {
                PuntosObtenidos = CalcularPuntos();
                EstaEvaluado = true;
            }
        }

        /// <summary>
        /// Valida que el pronóstico sea válido
        /// </summary>
        public bool EsValido()
        {
            return !string.IsNullOrWhiteSpace(UsuarioId) &&
                   PartidoId > 0 &&
                   GolesLocalPronosticado >= 0 &&
                   GolesVisitantePronosticado >= 0 &&
                   FechaPronostico < Partido.Fecha; // El pronóstico debe ser anterior al partido
        }
    }
}

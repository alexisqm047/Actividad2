using Escenario02.Dominio.Bridge.Enum;

namespace Escenario02.Aplicacion.Bridge.DTOs
{
    /// <summary>
    /// Información necesaria para crear una notificación.
    /// </summary>
    public class CrearNotificacionRequest
    {
        /// <summary>
        /// Tipo de notificación.
        /// Valores permitidos:
        /// Mensaje,
        /// Alerta,
        /// Advertencia,
        /// Confirmacion.
        /// </summary>
        public TipoNotificacion Tipo { get; set; }

        public TipoPlataforma Plataforma { get; set; }

        public string Mensaje { get; set; } = string.Empty;
    }
}

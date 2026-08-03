using Escenario02.Aplicacion.Bridge.Interfaces;
using Escenario02.Dominio.Bridge;
using Escenario02.Dominio.Bridge.Enum;
using Escenario02.Dominio.Bridge.Interfaces;

namespace Escenario02.Aplicacion.Bridge.Fabricas
{
    public class NotificacionFactory : INotificacionFactory
    {
        public Notificacion Crear(TipoNotificacion tipo,TipoPlataforma plataforma)
        {
            IPlataforma plataformaSeleccionada = plataforma switch
            {
                TipoPlataforma.Web => new PlataformaWeb(),
                TipoPlataforma.Movil => new PlataformaMovil(),
                TipoPlataforma.Escritorio => new PlataformaEscritorio(),
                _ => throw new ArgumentOutOfRangeException(nameof(plataforma))
            };

            return tipo switch
            {
                TipoNotificacion.Mensaje => new Mensaje(plataformaSeleccionada),
                TipoNotificacion.Alerta => new Alerta(plataformaSeleccionada),
                TipoNotificacion.Advertencia => new Advertencia(plataformaSeleccionada),
                TipoNotificacion.Confirmacion => new Confirmacion(plataformaSeleccionada),
                _ => throw new ArgumentOutOfRangeException(nameof(tipo))
            };
        }
    }
}

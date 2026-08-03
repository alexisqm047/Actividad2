using Escenario02.Dominio.Bridge;
using Escenario02.Dominio.Bridge.Enum;

namespace Escenario02.Aplicacion.Bridge.Interfaces
{

    public interface INotificacionFactory
    {
        Notificacion Crear(
            TipoNotificacion tipo,
            TipoPlataforma plataforma);
    }

}

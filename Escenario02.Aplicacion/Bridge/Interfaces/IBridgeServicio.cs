using Escenario02.Aplicacion.Bridge.DTOs;

namespace Escenario02.Aplicacion.Bridge.Interfaces
{
    public interface IBridgeService
    {
        ResultadoNotificacionDto Ejecutar(CrearNotificacionRequest request);
    }
}

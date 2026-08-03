using Escenario02.Aplicacion.Bridge.DTOs;
using Escenario02.Aplicacion.Bridge.Interfaces;

namespace Escenario02.Aplicacion.Bridge
{
    public class BridgeService : IBridgeService
    {
        private readonly INotificacionFactory notificacionFactory;

        public BridgeService(INotificacionFactory notificacionFactory)
        {
            this.notificacionFactory = notificacionFactory;
        }

        public ResultadoNotificacionDto Ejecutar(CrearNotificacionRequest request)
        {
            var notificacion = notificacionFactory.Crear(
                request.Tipo,
                request.Plataforma);

            return new ResultadoNotificacionDto
            {
                Tipo = request.Tipo.ToString(),
                Plataforma = request.Plataforma.ToString(),
                Resultado = notificacion.Enviar(request.Mensaje)
            };
        }
    }
}

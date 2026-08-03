using Escenario02.Aplicacion.Bridge;
using Escenario02.Aplicacion.Bridge.Fabricas;
using Escenario02.Aplicacion.Bridge.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace Escenario02.Aplicacion.InyeccionDependencias
{
    public static class InyectorDependencias
    {
        public static IServiceCollection AddAplicacion(this IServiceCollection services)
        {
            services.AddScoped<IBridgeService, BridgeService>();
            services.AddScoped<INotificacionFactory, NotificacionFactory>();

            return services;
        }
    }
}

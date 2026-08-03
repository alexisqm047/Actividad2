using Escenario02.Dominio.Bridge.Interfaces;

namespace Escenario02.Dominio.Bridge
{
    public abstract class Notificacion(IPlataforma plataforma)
    {
        protected readonly IPlataforma Plataforma = plataforma;

        public abstract string Enviar(string mensaje);
    }
}

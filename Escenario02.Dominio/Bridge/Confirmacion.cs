using Escenario02.Dominio.Bridge.Interfaces;

namespace Escenario02.Dominio.Bridge
{
    public class Confirmacion(IPlataforma plataforma) : Notificacion(plataforma)
    {
        public override string Enviar(string mensaje)
        {
            return Plataforma.Mostrar(mensaje);
        }
    }
}

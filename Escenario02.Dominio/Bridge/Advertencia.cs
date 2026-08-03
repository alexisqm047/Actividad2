using Escenario02.Dominio.Bridge.Interfaces;

namespace Escenario02.Dominio.Bridge
{
    public class Advertencia(IPlataforma plataforma) : Notificacion(plataforma)
    {
        public override string Enviar(string mensaje)
        {
            return Plataforma.Mostrar(mensaje);
        }
    }
    

}

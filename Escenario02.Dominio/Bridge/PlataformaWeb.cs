using Escenario02.Dominio.Bridge.Interfaces;

namespace Escenario02.Dominio.Bridge
{
    public class PlataformaWeb : IPlataforma
    {
        public string Mostrar(string mensaje)
        {
            return $"WEB -> {mensaje}";
        }
    }
}

using Escenario02.Dominio.Bridge.Interfaces;

namespace Escenario02.Dominio.Bridge
{
    public class PlataformaMovil : IPlataforma
    {
        public string Mostrar(string mensaje)
        {
            return $"MÓVIL -> {mensaje}";
        }
    }
}

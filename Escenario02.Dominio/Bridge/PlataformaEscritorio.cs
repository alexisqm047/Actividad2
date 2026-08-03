using Escenario02.Dominio.Bridge.Interfaces;

namespace Escenario02.Dominio.Bridge
{
    public class PlataformaEscritorio : IPlataforma
    {
        public string Mostrar(string mensaje)
        {
            return $"ESCRITORIO -> {mensaje}";
        }
    }
}

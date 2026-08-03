namespace Escenario01.Dominio.Entidades;

public class Automovil
{
    public string motor { get; set; }
    public string color { get; set; }
    public string llantas { get; set; }
    public string sistemaSonido { get; set; }
    public string interiores { get; set; }
    public string techo { get; set; }
    public string navegacionGps { get; set; }
    public decimal precio { get; set; }

    public Automovil(string _motor, string _color, string _llantas, string _sistemaSonido, string _interiores, string _techo, string _navegacionGps, decimal _precio) { 
        motor = _motor;
        color = _color;
        llantas = _llantas;
        sistemaSonido = _sistemaSonido;
        interiores = _interiores;
        techo = _techo;
        navegacionGps = _navegacionGps;
        precio = _precio;
    }
}

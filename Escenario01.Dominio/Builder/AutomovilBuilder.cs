using Escenario01.Dominio.Entidades;
using Escenario01.Dominio.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Escenario01.Dominio.Builder;

public class AutomovilBuilder : IAutomovilBuilder
{
    private string _motor, _color, _llantas, _sistemaSonido, _interiores, _techo, _gps;
    private decimal _precio;
    /*
     * private string _color;
     * private string _llantas;
     * private string _sistemaSonido;
     * private string _interiores;
     * private string _techo;
     * private string _gps;
     * private decimal _precio;
     */
    public Automovil Build()
    {

        return new Automovil(
            _motor,
            _color,
            _llantas,
            _sistemaSonido,
            _interiores,
            _techo,
            _gps,
            _precio);
    }
    public IAutomovilBuilder ConMotor(string motor)
    {
        _motor = motor;
        return this;
    }
    public IAutomovilBuilder ConColor(string color)
    {
        _color = color;
        return this;
    }
    public IAutomovilBuilder ConLlantas(string llantas)
    {
        _llantas = llantas;
        return this;
    }
    public IAutomovilBuilder ConSistemaSonido(string sonido)
    {
        _sistemaSonido = sonido;
        return this;
    }
    public IAutomovilBuilder ConInteriores(string interiores)
    {
        _interiores = interiores;
        return this;
    }
    public IAutomovilBuilder ConTechoSolar(string techo)
    {
        _techo = techo;
        return this;
    }
    public IAutomovilBuilder ConGps(string navegacionGps)
    {
        _gps = navegacionGps;
        return this;
    }
    public IAutomovilBuilder ConPrecio(decimal precio)
    {
        _precio = precio;
        return this;
    }
}

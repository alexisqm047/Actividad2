using Escenario01.Dominio.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Escenario01.Dominio.Interfaces
{
    public interface IAutomovilBuilder
    {
        IAutomovilBuilder ConMotor(string motor);
        IAutomovilBuilder ConColor(string color);
        IAutomovilBuilder ConLlantas(string llantas);
        IAutomovilBuilder ConSistemaSonido(string sonido);
        IAutomovilBuilder ConInteriores(string interiores);
        IAutomovilBuilder ConTechoSolar(string techo);
        IAutomovilBuilder ConGps(string navegacionGps);
        IAutomovilBuilder ConPrecio(decimal precio);
        Automovil Build();
    }
}

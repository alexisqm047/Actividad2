using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Escenario01.Aplicacion.Dtos;

public class dtoCrearAutomovilRequest
{
    public string motor { get; set; }
    public string color { get; set; } = string.Empty;
    public string llantas { get; set; } = string.Empty;
    public string sistemaSonido { get; set; } = string.Empty;
    public string interiores { get; set; } = string.Empty;
    public bool tieneTecho { get; set; }
    public string techo { get; set; } = string.Empty;
    public bool tieneGps { get; set; }
    public string gps {  get; set; } = string.Empty;
    public decimal precio { get; set; }
}

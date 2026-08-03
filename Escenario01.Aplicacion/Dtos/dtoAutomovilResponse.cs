using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Escenario01.Aplicacion.Dtos;

public class dtoAutomovilResponse
{
    public string motor { get; set; } = string.Empty;
    public string color { get; set; } = string.Empty;
    public string llantas { get; set; } = string.Empty;
    public string sistemaSonido { get; set; } = string.Empty;
    public string interiores { get; set; } = string.Empty;
    public string techo { get; set; } = string.Empty;
    public string gps { get; set; } = string.Empty;
    public decimal precio { get; set; }
}

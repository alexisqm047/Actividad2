using Escenario01.Aplicacion.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Escenario01.Aplicacion.Interfaces;

public interface IAutomovilService
{
    Task<dtoAutomovilResponse> CrearAsync(dtoCrearAutomovilRequest request);
}

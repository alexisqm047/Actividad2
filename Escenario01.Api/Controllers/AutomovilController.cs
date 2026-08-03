using Escenario01.Aplicacion.Interfaces;
using Escenario01.Aplicacion.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace Escenario01.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AutomovilController : ControllerBase
{
    private readonly IAutomovilService _service;

    public AutomovilController(
        IAutomovilService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<ActionResult<dtoAutomovilResponse>> Crear(
        dtoCrearAutomovilRequest request)
    {
        var automovil = await _service.CrearAsync(request);

        return CreatedAtAction(
            nameof(Crear),
            automovil);
    }
}

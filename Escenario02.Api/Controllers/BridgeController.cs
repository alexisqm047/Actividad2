using Escenario02.Aplicacion.Bridge.DTOs;
using Escenario02.Aplicacion.Bridge.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Escenario02.Api.Controllers
{
    /// <summary>
    /// Permite enviar una notificación utilizando el patrón Bridge,
    /// desacoplando el tipo de notificación de la plataforma donde será mostrada.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class BridgeController : ControllerBase
    {
        private readonly IBridgeService bridgeService;

        public BridgeController(IBridgeService bridgeService)
        {
            this.bridgeService = bridgeService;
        }

        /// <summary>
        /// Envía una notificación a la plataforma seleccionada.
        /// </summary>
        /// <remarks>
        /// Permite combinar diferentes tipos de notificación con diferentes plataformas.
        ///
        /// Tipos de notificación disponibles:
        /// - Mensaje
        /// - Alerta
        /// - Advertencia
        /// - Confirmacion
        ///
        /// Plataformas disponibles:
        /// - Web
        /// - Movil
        /// - Escritorio
        ///
        /// Ejemplo:
        ///
        ///     POST /api/Bridge
        ///     {
        ///         "tipo":"Mensaje",
        ///         "plataforma":"Web",
        ///         "mensaje":"Bienvenido al sistema"
        ///     }
        ///
        /// </remarks>
        /// <param name="request">Datos de la notificación.</param>
        /// <returns>Resultado de la operación.</returns>
        /// <response code="200">Notificación enviada correctamente.</response>
        /// <response code="400">La plataforma o el tipo de notificación no son válidos.</response>
        [HttpPost]
        [ProducesResponseType(typeof(ResultadoNotificacionDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult Ejecutar(CrearNotificacionRequest request)
        {
            var resultado = bridgeService.Ejecutar(request);

            Console.ForegroundColor = ConsoleColor.Yellow;

            Console.WriteLine("========== BRIDGE ==========");
            Console.WriteLine($"Tipo: {resultado.Tipo}");
            Console.WriteLine($"Plataforma: {resultado.Plataforma}");
            Console.WriteLine($"Resultado: {resultado.Resultado}");

            Console.ResetColor();

            return Ok(resultado);
        }
    }
}

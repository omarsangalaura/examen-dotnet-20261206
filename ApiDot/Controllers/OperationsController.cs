using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiDot.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OperationsController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        private DateTime _logInDateTime;
        private readonly bool _validState;

        public OperationsController(IConfiguration configuration)
        {
            // Inicialización del controlador
            _configuration = configuration;
            _validState = !string.IsNullOrEmpty(configuration["UserName"]) && !string.IsNullOrEmpty(configuration["Password"]);
        }

        [HttpPost("session")]
        public IActionResult StartNewSession([FromBody] UserCredentialDto userCredentials)
        {
            // Verficiar estado del sistema
            if (!_validState)
                return Problem("El sistema no está configurado correctamente.");
            // Verificar credenciales no vacías
            if (string.IsNullOrEmpty(userCredentials.UserName) || string.IsNullOrEmpty(userCredentials.Password))
                return BadRequest("Las credenciales no son válidas.");
            // Verificar credenciales con la configuración
            var envUserName = _configuration["USERNAME"];
            var envPassword = _configuration["PASSWORD"];

            if (userCredentials.UserName == envUserName && userCredentials.Password == envPassword)
            {
                _logInDateTime = DateTime.Now;
                return Ok(_logInDateTime);
            }
            else
                return Unauthorized("Credenciales incorrectas.");
        }

        [HttpGet("session")]
        public IActionResult GetSession()
        {
            // Verificar estado del sistema
            if (!_validState)
                return Problem("El sistema no está configurado correctamente.");
            // Retornar la fecha y hora de inicio de sesión
            return Ok(_logInDateTime);
        }

        [HttpDelete("session")]
        public IActionResult EndSession()
        {
            // Verificar estado del sistema
            if (!_validState)
                return Problem("El sistema no está configurado correctamente.");
            // Finalizar la sesión
            _logInDateTime = default;
            return Ok(_logInDateTime);
        }
    }
}

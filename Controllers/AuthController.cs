using CP_Microservices.Models;
using CP_Microservices.Services;
using Microsoft.AspNetCore.Mvc;

namespace CP_Microservices.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly UsuarioService _usuarioService;
        public AuthController(UsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] string userId)
        {
            try
            {
                var usuario = await _usuarioService.ObterUsuarioAsync(userId);
                if (usuario == null)
                    return NotFound("Usuário não encontrado.");
                return Ok(usuario);
            }
            catch (Exception ex)
            {
                // Logar o erro (ex: ILogger)
                return StatusCode(500, "Erro interno ao processar o login.");
            }
        }
    }
}

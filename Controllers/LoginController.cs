using API_CINESENAI.DTO;
using API_CINESENAI.Interfaces;
using API_CINESENAI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;

namespace API_CINESENAI.Controllers
{
    /// <summary>Recebe e-mail e senha e devolve o token JWT.</summary>
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IConfiguration _configuration;

        public LoginController(IUsuarioRepository usuarioRepository, IConfiguration configuration)
        {
            _usuarioRepository = usuarioRepository;
            _configuration = configuration;
        }

        // POST api/login
        [HttpPost]
        public IActionResult Logar(LoginDTO login)
        {
            Usuarios? usuario = _usuarioRepository.Autenticar(login.Email, login.Senha);

            if (usuario == null)
                return Unauthorized("E-mail ou senha inválidos.");

            // Informações que vão dentro do token
            var claims = new List<Claim>
            {
                new Claim("id", usuario.Id.ToString()),
                new Claim("tipo", usuario.Cargo.ToLower()) // usado no [Authorize(Roles = "admin")]
            };

            var chave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Chave"]!));

            var token = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddHours(10),
                SigningCredentials = new SigningCredentials(chave, SecurityAlgorithms.HmacSha256)
            };

            return Ok(new { token = new JsonWebTokenHandler().CreateToken(token) });
        }
    }
}

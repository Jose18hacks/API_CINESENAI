using API_CINESENAI.DTO;
using API_CINESENAI.Interfaces;
using API_CINESENAI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API_CINESENAI.Controllers
{
    /// <summary>CRUD de usuário — use como modelo para os outros controllers.</summary>
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // todas as rotas pedem token, menos as marcadas com [AllowAnonymous]
    public class UsuarioController : ControllerBase
    {
        private readonly IUsuarioRepository _usuarioRepository;

        public UsuarioController(IUsuarioRepository usuarioRepository)
        {
            _usuarioRepository = usuarioRepository;
        }

        // GET api/usuario
        [HttpGet]
        public IActionResult ListarTodos()
        {
            var lista = _usuarioRepository.ListarTodos().Select(ParaResposta);
            return Ok(lista); // 200
        }

        // GET api/usuario/{id}
        [HttpGet("{id}")]
        public IActionResult BuscarPorId(Guid id)
        {
            Usuario? usuario = _usuarioRepository.BuscarPorId(id);

            if (usuario == null)
                return NotFound(); // 404

            return Ok(ParaResposta(usuario));
        }

        // POST api/usuario
        [HttpPost]
        [AllowAnonymous] // cadastro liberado sem token
        public IActionResult Cadastrar(UsuarioCadastroDTO dto)
        {
            if (_usuarioRepository.BuscarPorEmail(dto.Email) != null)
                return Conflict("E-mail já cadastrado."); // 409

            var usuario = new Usuario
            {
                Nome = dto.Nome,
                Email = dto.Email,
                Senha = dto.Senha,
                Perfil = dto.Perfil
            };

            _usuarioRepository.Cadastrar(usuario);
            return Created(); // 201
        }

        // PUT api/usuario/{id}
        [HttpPut("{id}")]
        public IActionResult Atualizar(Guid id, UsuarioCadastroDTO dto)
        {
            if (_usuarioRepository.BuscarPorId(id) == null)
                return NotFound();

            var usuario = new Usuario
            {
                Nome = dto.Nome,
                Email = dto.Email,
                Senha = dto.Senha,
                Perfil = dto.Perfil
            };

            _usuarioRepository.Atualizar(id, usuario);
            return NoContent(); // 204
        }

        // DELETE api/usuario/{id}
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")] // só Admin pode apagar
        public IActionResult Deletar(Guid id)
        {
            if (_usuarioRepository.BuscarPorId(id) == null)
                return NotFound();

            _usuarioRepository.Deletar(id);
            return NoContent();
        }

        // Converte a entidade para o DTO de resposta (esconde a senha)
        private static UsuarioRespostaDTO ParaResposta(Usuario u) => new()
        {
            IdUsuario = u.IdUsuario,
            Nome = u.Nome,
            Email = u.Email,
            Perfil = u.Perfil
        };
    }
}

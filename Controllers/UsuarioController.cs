using API_CINESENAI.DTO;
using API_CINESENAI.Interfaces;
using API_CINESENAI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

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
            Usuarios? usuario = _usuarioRepository.BuscarPorId(id);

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

            var usuario = new Usuarios
            {
                Nome = dto.Nome,
                Email = dto.Email,
                Cargo = dto.Cargo
            };

            _usuarioRepository.Cadastrar(usuario, dto.Senha);
            return Created(); // 201
        }

        // PUT api/usuario/{id}
        [HttpPut("{id}")]
        public IActionResult Atualizar(Guid id, UsuarioCadastroDTO dto)
        {
            if (_usuarioRepository.BuscarPorId(id) == null)
                return NotFound();

            var usuario = new Usuarios
            {
                Nome = dto.Nome,
                Email = dto.Email,
                Cargo = dto.Cargo
            };

            _usuarioRepository.Atualizar(id, usuario, dto.Senha);
            return NoContent(); // 204
        }

        // DELETE api/usuario/{id}
        [HttpDelete("{id}")]
        [Authorize(Roles = "admin")] // só admin pode apagar
        public IActionResult Deletar(Guid id)
        {
            if (_usuarioRepository.BuscarPorId(id) == null)
                return NotFound();

            try
            {
                _usuarioRepository.Deletar(id);
            }
            catch (DbUpdateException)
            {
                return Conflict("Usuário possui reservas ou avaliações."); // 409
            }

            return NoContent();
        }

        // Converte a entidade para o DTO de resposta (esconde a senha)
        private static UsuarioRespostaDTO ParaResposta(Usuarios u) => new()
        {
            Id = u.Id,
            Nome = u.Nome,
            Email = u.Email,
            Cargo = u.Cargo,
            CriadoEm = u.CriadoEm
        };
    }
}

using API_CINESENAI.Contexts;
using API_CINESENAI.Interfaces;
using API_CINESENAI.Models;

namespace API_CINESENAI.Repositories
{
    /// <summary>Implementa o CRUD de usuário usando o Entity Framework.</summary>
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly CineSenaiContext _context;

        public UsuarioRepository(CineSenaiContext context)
        {
            _context = context;
        }

        // SELECT * FROM Usuario
        public List<Usuario> ListarTodos()
        {
            return _context.Usuario.ToList();
        }

        // SELECT * FROM Usuario WHERE IdUsuario = @id
        public Usuario? BuscarPorId(Guid id)
        {
            return _context.Usuario.Find(id);
        }

        public Usuario? BuscarPorEmail(string email)
        {
            return _context.Usuario.FirstOrDefault(u => u.Email == email);
        }

        public Usuario? BuscarPorEmailESenha(string email, string senha)
        {
            return _context.Usuario.FirstOrDefault(u => u.Email == email && u.Senha == senha);
        }

        // INSERT INTO Usuario
        public void Cadastrar(Usuario usuario)
        {
            _context.Usuario.Add(usuario);
            _context.SaveChanges();
        }

        // UPDATE Usuario SET ... WHERE IdUsuario = @id
        public void Atualizar(Guid id, Usuario usuario)
        {
            Usuario? encontrado = _context.Usuario.Find(id);

            if (encontrado != null)
            {
                encontrado.Nome = usuario.Nome;
                encontrado.Email = usuario.Email;
                encontrado.Senha = usuario.Senha;
                encontrado.Perfil = usuario.Perfil;

                _context.SaveChanges();
            }
        }

        // DELETE FROM Usuario WHERE IdUsuario = @id
        public void Deletar(Guid id)
        {
            Usuario? encontrado = _context.Usuario.Find(id);

            if (encontrado != null)
            {
                _context.Usuario.Remove(encontrado);
                _context.SaveChanges();
            }
        }
    }
}

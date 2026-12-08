namespace API_CINESENAI.DTO
{
    /// <summary>Dados devolvidos pela API (sem a senha).</summary>
    public class UsuarioRespostaDTO
    {
        public Guid IdUsuario { get; set; }
        public string Nome { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Perfil { get; set; } = null!;
    }
}

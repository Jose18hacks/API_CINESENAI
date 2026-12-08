namespace API_CINESENAI.DTO
{
    /// <summary>Dados que o cliente envia para cadastrar ou atualizar um usuário.</summary>
    public class UsuarioCadastroDTO
    {
        public string Nome { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Senha { get; set; } = null!;
        public string Perfil { get; set; } = null!; // "Admin" ou "Comum"
    }
}

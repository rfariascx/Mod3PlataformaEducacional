namespace Api.Web.Infra.Auth
{
    public class Usuario
    {
        public Guid Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string SenhaHash { get; set; } = string.Empty;
        public string Role { get; set; } = "Aluno"; // Aluno ou Administrador
        public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
    }
}

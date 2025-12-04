using System.ComponentModel.DataAnnotations;

namespace Api.Web.DTOs
{
    public record LoginRequest
    {
        [Required(ErrorMessage = "Email é obrigatório")]
        [EmailAddress(ErrorMessage = "Email inválido")]
        public string Email { get; init; } = string.Empty;

        [Required(ErrorMessage = "Senha é obrigatória")]
        [MinLength(6, ErrorMessage = "Senha deve ter no mínimo 6 caracteres")]
        public string Senha { get; init; } = string.Empty;
    }

    public record LoginResponse(string Token, string Email, string Nome, string Role);

    public record RegistrarUsuarioRequest
    {
        [Required(ErrorMessage = "Nome é obrigatório")]
        public string Nome { get; init; } = string.Empty;

        [Required(ErrorMessage = "Email é obrigatório")]
        [EmailAddress(ErrorMessage = "Email inválido")]
        public string Email { get; init; } = string.Empty;

        [Required(ErrorMessage = "Senha é obrigatória")]
        [MinLength(6, ErrorMessage = "Senha deve ter no mínimo 6 caracteres")]
        public string Senha { get; init; } = string.Empty;

        public string Role { get; init; } = "Aluno"; // Aluno ou Administrador
    }

    public record RegistrarUsuarioResponse(Guid UsuarioId, string Email, string? Erro = null)
    {
        public bool Sucesso => string.IsNullOrEmpty(Erro);
    }
}

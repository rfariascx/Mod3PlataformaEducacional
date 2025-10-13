using System;

namespace BC.Conteudo
{
    public class Aula
    {
        private Aula()
        {
            Titulo = string.Empty;
        }

        public Guid Id { get; private set; }
        public string Titulo { get; private set; }
        public string? MaterialUrl { get; private set; }
        public Guid CursoId { get; private set; }
        public Curso Curso { get; private set; } = null!;

        public Aula(string titulo, string? materialUrl)
        {
            if (string.IsNullOrWhiteSpace(titulo))
                throw new ArgumentException("Título da aula não pode ser vazio.", nameof(titulo));

            Id = Guid.NewGuid();
            Titulo = titulo.Trim();
            MaterialUrl = materialUrl;
        }
    }
}

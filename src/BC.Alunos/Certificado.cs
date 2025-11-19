using System;

namespace BC.Alunos
{
    public class Certificado
    {
        public Guid Id { get; private set; }
        public Guid AlunoId { get; private set; }
        public Guid MatriculaId { get; private set; }
        public string CursoNome { get; private set; }
        public DateTime DataEmissao { get; private set; }
        public string CodigoVerificacao { get; private set; }

        protected Certificado() { }

        public Certificado(Guid alunoId, Guid matriculaId, string cursoNome)
        {
            Id = Guid.NewGuid();
            AlunoId = alunoId;
            MatriculaId = matriculaId;
            CursoNome = cursoNome;
            DataEmissao = DateTime.UtcNow;
            CodigoVerificacao = Guid.NewGuid().ToString("N")[..10].ToUpperInvariant();
        }
    }
}

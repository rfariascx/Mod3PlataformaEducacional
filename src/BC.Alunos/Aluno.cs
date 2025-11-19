using System;
using System.Collections.Generic;
using System.Linq;
using BC.Alunos;

namespace BC.Alunos
{
    public class Aluno
    {
        private readonly List<Matricula> _matriculas = new();
        private readonly List<Certificado> _certificados = new();

        public Guid Id { get; private set; }
        public string Nome { get; private set; }
        public string Email { get; private set; }

        public IReadOnlyCollection<Matricula> Matriculas => _matriculas.AsReadOnly();
        public IReadOnlyCollection<Certificado> Certificados => _certificados.AsReadOnly();

        protected Aluno() { }

        public Aluno(string nome, string email)
        {
            if (string.IsNullOrWhiteSpace(nome))
                throw new ArgumentException("Nome do aluno não pode ser vazio.", nameof(nome));
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email do aluno não pode ser vazio.", nameof(email));

            Id = Guid.NewGuid();
            Nome = nome.Trim();
            Email = email.Trim();
        }

        public Matricula MatricularEmCurso(Guid cursoId)
        {
            var matricula = new Matricula(Id, cursoId);
            _matriculas.Add(matricula);
            return matricula;
        }

        public Certificado GerarCertificado(Guid matriculaId, string cursoNome)
        {
            var matricula = _matriculas.FirstOrDefault(m => m.Id == matriculaId);
            if (matricula == null || matricula.Status != StatusMatricula.Concluida)
                throw new InvalidOperationException("Curso não concluído, não é possível gerar certificado.");

            var certificado = new Certificado(Id, matriculaId, cursoNome);
            _certificados.Add(certificado);
            return certificado;
        }
    }
}

using System;
using BC.Alunos;
using FluentAssertions;
using Xunit;

namespace BC.Alunos.Tests.Domain
{
    public class AlunoTests
    {
        [Fact]
        public void Deve_Criar_Matricula_Pendente_Pagamento()
        {
            var aluno = new Aluno("João Silva", "joao@email.com");
            var cursoId = Guid.NewGuid();

            var matricula = aluno.MatricularEmCurso(cursoId);

            matricula.Should().NotBeNull();
            matricula.Status.Should().Be(StatusMatricula.PendentePagamento);
            matricula.AlunoId.Should().Be(aluno.Id);
            matricula.CursoId.Should().Be(cursoId);
        }

        [Fact]
        public void Deve_Confirmar_Pagamento_Matricula()
        {
            var aluno = new Aluno("Maria Souza", "maria@email.com");
            var cursoId = Guid.NewGuid();
            var matricula = aluno.MatricularEmCurso(cursoId);

            matricula.ConfirmarPagamento();

            matricula.Status.Should().Be(StatusMatricula.Ativa);
        }

        [Fact]
        public void Deve_Gerar_Certificado_Apos_Conclusao()
        {
            var aluno = new Aluno("Carlos Pereira", "carlos@email.com");
            var cursoId = Guid.NewGuid();
            var matricula = aluno.MatricularEmCurso(cursoId);
            matricula.ConfirmarPagamento();
            matricula.ConcluirCurso();

            var certificado = aluno.GerarCertificado(matricula.Id, "Curso de DDD");

            certificado.Should().NotBeNull();
            certificado.AlunoId.Should().Be(aluno.Id);
            certificado.MatriculaId.Should().Be(matricula.Id);
            certificado.CursoNome.Should().Be("Curso de DDD");
            certificado.CodigoVerificacao.Should().NotBeNullOrWhiteSpace();
        }
    }
}

using System;
using BC.Alunos;
using FluentAssertions;
using Xunit;

namespace BC.Alunos.Tests.Domain
{
    public class AlunoTests
    {
        [Fact]
        public void Construtor_DeveCriarAluno_QuandoDadosValidos()
        {
            // Act
            var aluno = new Aluno("João Silva", "joao@email.com");

            // Assert
            aluno.Id.Should().NotBe(Guid.Empty);
            aluno.Nome.Should().Be("João Silva");
            aluno.Email.Should().Be("joao@email.com");
            aluno.Matriculas.Should().BeEmpty();
            aluno.Certificados.Should().BeEmpty();
        }

        [Fact]
        public void Construtor_DeveLancarExcecao_QuandoNomeVazio()
        {
            // Act & Assert
            Action act = () => new Aluno("", "joao@email.com");
            act.Should().Throw<ArgumentException>().WithMessage("Nome do aluno não pode ser vazio.*");
        }

        [Fact]
        public void Construtor_DeveLancarExcecao_QuandoEmailVazio()
        {
            // Act & Assert
            Action act = () => new Aluno("João Silva", "");
            act.Should().Throw<ArgumentException>().WithMessage("Email do aluno não pode ser vazio.*");
        }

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

        [Fact]
        public void GerarCertificado_DeveLancarExcecao_QuandoMatriculaNaoEncontrada()
        {
            var aluno = new Aluno("João Silva", "joao@email.com");

            // Act & Assert
            Action act = () => aluno.GerarCertificado(Guid.NewGuid(), "Curso de DDD");
            act.Should().Throw<InvalidOperationException>().WithMessage("Curso não concluído, não é possível gerar certificado.");
        }

        [Fact]
        public void GerarCertificado_DeveLancarExcecao_QuandoCursoNaoConcluido()
        {
            var aluno = new Aluno("João Silva", "joao@email.com");
            var cursoId = Guid.NewGuid();
            var matricula = aluno.MatricularEmCurso(cursoId);
            matricula.ConfirmarPagamento(); // Ativa, mas não concluída

            // Act & Assert
            Action act = () => aluno.GerarCertificado(matricula.Id, "Curso de DDD");
            act.Should().Throw<InvalidOperationException>().WithMessage("Curso não concluído, não é possível gerar certificado.");
        }
    }
}

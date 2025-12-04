using System;
using BC.Alunos;
using FluentAssertions;
using Xunit;

namespace BC.Alunos.Tests.Domain
{
    public class MatriculaTests
    {
        [Fact]
        public void Deve_Criar_Matricula_Com_Status_Pendente()
        {
            var alunoId = Guid.NewGuid();
            var cursoId = Guid.NewGuid();

            var matricula = new Matricula(alunoId, cursoId);

            matricula.Should().NotBeNull();
            matricula.Status.Should().Be(StatusMatricula.PendentePagamento);
            matricula.AlunoId.Should().Be(alunoId);
            matricula.CursoId.Should().Be(cursoId);
            matricula.DataMatricula.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        }

        [Fact]
        public void Deve_Confirmar_Pagamento()
        {
            var matricula = new Matricula(Guid.NewGuid(), Guid.NewGuid());

            matricula.ConfirmarPagamento();

            matricula.Status.Should().Be(StatusMatricula.Ativa);
        }

        [Fact]
        public void Nao_Deve_Confirmar_Pagamento_Duplicado()
        {
            var matricula = new Matricula(Guid.NewGuid(), Guid.NewGuid());
            matricula.ConfirmarPagamento();

            var act = () => matricula.ConfirmarPagamento();

            act.Should().Throw<InvalidOperationException>()
                .WithMessage("Pagamento já confirmado ou matrícula inválida.");
        }

        [Fact]
        public void Deve_Concluir_Curso()
        {
            var matricula = new Matricula(Guid.NewGuid(), Guid.NewGuid());
            matricula.ConfirmarPagamento();

            matricula.ConcluirCurso();

            matricula.Status.Should().Be(StatusMatricula.Concluida);
        }

        [Fact]
        public void Nao_Deve_Concluir_Curso_Sem_Pagamento()
        {
            var matricula = new Matricula(Guid.NewGuid(), Guid.NewGuid());

            var act = () => matricula.ConcluirCurso();

            act.Should().Throw<InvalidOperationException>()
                .WithMessage("Somente matrículas ativas podem ser concluídas.");
        }
    }
}

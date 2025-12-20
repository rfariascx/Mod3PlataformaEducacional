using System;
using System.Threading.Tasks;
using BC.Alunos;
using FluentAssertions;
using Xunit;

namespace BC.Alunos.Tests
{
    public class ConfirmarPagamentoMatriculaHandlerTests
    {
        [Fact]
        public async Task Handle_Deve_Retornar_PacienteNaoEncontrada_Quando_Matricula_Null()
        {
            var repo = new InMemoryMatriculaRepositorio();
            var handler = new ConfirmarPagamentoMatriculaHandler(repo);

            var response = await handler.Handle(new ConfirmarPagamentoMatriculaRequest(Guid.NewGuid()));

            response.Sucesso.Should().BeFalse();
            response.Erro.Should().Contain("Matrícula não encontrada");
        }

        [Fact]
        public async Task Handle_Deve_Confirmar_Pagamento_E_Atualizar_Repositorio()
        {
            var matricula = new Matricula(Guid.NewGuid(), Guid.NewGuid());
            var repo = new InMemoryMatriculaRepositorio();
            repo.OnObterPorIdAsync = id => Task.FromResult<Matricula?>(matricula);
            var handler = new ConfirmarPagamentoMatriculaHandler(repo);

            var response = await handler.Handle(new ConfirmarPagamentoMatriculaRequest(Guid.NewGuid()));

            response.Sucesso.Should().BeTrue();
            repo.Updated.Should().NotBeNull();
            repo.Updated!.Status.Should().Be(StatusMatricula.Ativa);
        }

        private class InMemoryMatriculaRepositorio : IMatriculaRepositorio
        {
            public Matricula? Updated { get; private set; }
            public Func<Guid, Task<Matricula?>>? OnObterPorIdAsync { get; set; }

            public Task AdicionarAsync(Matricula matricula) => Task.CompletedTask;

            public Task AtualizarAsync(Matricula matricula)
            {
                Updated = matricula;
                return Task.CompletedTask;
            }

            public Task<bool> AlunoJaMatriculadoNoCursoAsync(Guid alunoId, Guid cursoId) => Task.FromResult(false);

            public Task<Matricula?> ObterPorIdAsync(Guid id)
            {
                if (OnObterPorIdAsync != null)
                    return OnObterPorIdAsync(id);

                return Task.FromResult<Matricula?>(null);
            }

            public Task<System.Collections.Generic.IEnumerable<Matricula>> ObterPorAlunoAsync(Guid alunoId) => Task.FromResult<System.Collections.Generic.IEnumerable<Matricula>>(System.Array.Empty<Matricula>());

            public Task<System.Collections.Generic.IEnumerable<Matricula>> ObterPorCursoAsync(Guid cursoId) => Task.FromResult<System.Collections.Generic.IEnumerable<Matricula>>(System.Array.Empty<Matricula>());
        }
    }
}

using System;
using System.Threading;
using System.Threading.Tasks;
using Xunit;
using BC.Conteudo;
using CursoDominio = BC.Conteudo.Curso;

namespace BC.Conteudo.Tests
{
    public class CadastrarAulaEmCursoHandlerTests
    {
        [Fact]
        public async Task DeveAdicionarAulaNoCursoESalvar()
        {
            var curso = new CursoDominio("DDD", "Agregados", 8);
            var repositorio = new CursoRepositorioFalso(curso);
            var handler = new CadastrarAulaEmCursoHandler(repositorio);
            var requisicao = new CadastrarAulaEmCursoRequest("Aula 1", "http://mat/1");

            var resposta = await handler.ExecutarAsync(curso.Id, requisicao, CancellationToken.None);

            Assert.True(resposta.Sucesso);
            Assert.Equal(1, repositorio.Salvos);
            var unicaAula = Assert.Single(curso.Aulas);
            Assert.Equal("Aula 1", unicaAula.Titulo);
        }

        [Fact]
        public async Task DeveFalharQuandoCursoNaoExiste()
        {
            var repositorio = new CursoRepositorioFalso(null);
            var handler = new CadastrarAulaEmCursoHandler(repositorio);
            var requisicao = new CadastrarAulaEmCursoRequest("Aula inaugural", null);

            var resposta = await handler.ExecutarAsync(Guid.NewGuid(), requisicao, CancellationToken.None);

            Assert.False(resposta.Sucesso);
            Assert.Contains("Curso não encontrado", resposta.Erro);
        }

        private class CursoRepositorioFalso : ICursoRepositorio
        {
            private readonly CursoDominio? _curso;
            public int Salvos { get; private set; }

            public CursoRepositorioFalso(CursoDominio? curso) => _curso = curso;

            public Task AdicionarAsync(CursoDominio curso, CancellationToken ct = default)
                => Task.CompletedTask;

            public Task<CursoDominio?> ObterPorIdAsync(Guid id, CancellationToken ct = default)
                => Task.FromResult(_curso is not null && _curso.Id == id ? _curso : null);

            public Task AtualizarAsync(Guid cursoId, Aula novaAula, CancellationToken ct = default)
            {
                _curso?.AdicionarAula(novaAula);
                Salvos++;
                return Task.CompletedTask;
            }

            public Task AtualizarAsync(CursoDominio curso, CancellationToken ct = default)
                => Task.CompletedTask;
        }
    }
}

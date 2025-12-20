using System;
using System.Threading;
using System.Threading.Tasks;
using Xunit;
using BC.Conteudo;
using CursoDominio = BC.Conteudo.Curso;

namespace BC.Conteudo.Tests
{
    public class CadastrarCursoHandlerTests
    {
        [Fact]
        public async Task DeveCadastrarCursoChamandoRepositorio()
        {
            var repositorio = new CursoRepositorioFalso();
            var handler = new CadastrarCursoHandler(repositorio);
            var requisicao = new CadastrarCursoRequest("Curso de Teste", "Descrição do curso de teste", 40);

            var resposta = await handler.ExecutarAsync(requisicao, CancellationToken.None);

            Assert.True(resposta.Sucesso);
            Assert.NotEqual(Guid.Empty, resposta.CursoId);
            Assert.Equal(1, repositorio.Salvos);
        }

        [Fact]
        public async Task DeveFalharNaViolacaoRegraDeDominio()
        {
            var repositorio = new CursoRepositorioFalso();
            var handler = new CadastrarCursoHandler(repositorio);
            var requisicao = new CadastrarCursoRequest("", "Descrição do curso de teste", 40);

            var resposta = await handler.ExecutarAsync(requisicao, CancellationToken.None);

            Assert.False(resposta.Sucesso);
            Assert.Equal(Guid.Empty, resposta.CursoId);
            Assert.Contains("Nome do curso", resposta.Erro);
        }

        [Fact]
        public async Task DeveFalharQuandoDescricaoVazia()
        {
            var repositorio = new CursoRepositorioFalso();
            var handler = new CadastrarCursoHandler(repositorio);
            var requisicao = new CadastrarCursoRequest("Curso de Teste", "", 40);

            var resposta = await handler.ExecutarAsync(requisicao, CancellationToken.None);

            Assert.False(resposta.Sucesso);
            Assert.Equal(Guid.Empty, resposta.CursoId);
            Assert.Contains("Descrição do curso", resposta.Erro);
        }

        [Fact]
        public async Task DeveFalharQuandoCargaHorariaInvalida()
        {
            var repositorio = new CursoRepositorioFalso();
            var handler = new CadastrarCursoHandler(repositorio);
            var requisicao = new CadastrarCursoRequest("Curso de Teste", "Descrição", 0);

            var resposta = await handler.ExecutarAsync(requisicao, CancellationToken.None);

            Assert.False(resposta.Sucesso);
            Assert.Equal(Guid.Empty, resposta.CursoId);
            Assert.Contains("Carga horária", resposta.Erro);
        }

        [Fact]
        public async Task DeveFalharQuandoRepositorioLancaExcecao()
        {
            var repositorio = new CursoRepositorioComErro();
            var handler = new CadastrarCursoHandler(repositorio);
            var requisicao = new CadastrarCursoRequest("Curso de Teste", "Descrição", 40);

            await Assert.ThrowsAsync<Exception>(() => handler.ExecutarAsync(requisicao, CancellationToken.None));
        }

        private class CursoRepositorioFalso : ICursoRepositorio
        {
            public int Salvos { get; private set; }

            public Task AdicionarAsync(CursoDominio curso, CancellationToken ct = default)
            {
                Salvos++;
                return Task.CompletedTask;
            }

            public Task<CursoDominio?> ObterPorIdAsync(Guid id, CancellationToken ct = default)
                => Task.FromResult<CursoDominio?>(null);

            public Task AtualizarAsync(Guid cursoId, Aula novaAula, CancellationToken ct = default)
                => Task.CompletedTask;
        }

        private class CursoRepositorioComErro : ICursoRepositorio
        {
            public Task AdicionarAsync(CursoDominio curso, CancellationToken ct = default)
            {
                throw new Exception("Erro no repositório");
            }

            public Task<CursoDominio?> ObterPorIdAsync(Guid id, CancellationToken ct = default)
                => Task.FromResult<CursoDominio?>(null);

            public Task AtualizarAsync(Guid cursoId, Aula novaAula, CancellationToken ct = default)
                => Task.CompletedTask;
        }
    }
}

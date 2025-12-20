using System;
using System.Threading.Tasks;
using BC.Alunos;
using FluentAssertions;
using Moq;
using Xunit;

namespace BC.Alunos.Tests.Handlers
{
    public class CriarAlunoHandlerTests
    {
        private readonly Mock<IAlunoRepositorio> _repositorioMock;
        private readonly CriarAlunoHandler _handler;

        public CriarAlunoHandlerTests()
        {
            _repositorioMock = new Mock<IAlunoRepositorio>();
            _handler = new CriarAlunoHandler(_repositorioMock.Object);
        }

        [Fact]
        public async Task Deve_Criar_Aluno_Com_Sucesso()
        {
            var request = new CriarAlunoRequest("João Silva", "joao@email.com");
            _repositorioMock.Setup(r => r.EmailJaExisteAsync(request.Email)).ReturnsAsync(false);
            _repositorioMock.Setup(r => r.AdicionarAsync(It.IsAny<Aluno>())).Returns(Task.CompletedTask);

            var response = await _handler.Handle(request);

            response.Sucesso.Should().BeTrue();
            response.AlunoId.Should().NotBe(Guid.Empty);
            response.Erro.Should().BeNull();
            _repositorioMock.Verify(r => r.AdicionarAsync(It.Is<Aluno>(a => a.Nome == request.Nome && a.Email == request.Email)), Times.Once);
        }

        [Fact]
        public async Task Deve_Retornar_Erro_Quando_Email_Ja_Existe()
        {
            var request = new CriarAlunoRequest("João Silva", "joao@email.com");
            _repositorioMock.Setup(r => r.EmailJaExisteAsync(request.Email)).ReturnsAsync(true);

            var response = await _handler.Handle(request);

            response.Sucesso.Should().BeFalse();
            response.AlunoId.Should().Be(Guid.Empty);
            response.Erro.Should().Be("Email já cadastrado.");
            _repositorioMock.Verify(r => r.AdicionarAsync(It.IsAny<Aluno>()), Times.Never);
        }

        [Fact]
        public async Task Deve_Retornar_Erro_Quando_Excecao_Ocorre()
        {
            var request = new CriarAlunoRequest("João Silva", "joao@email.com");
            _repositorioMock.Setup(r => r.EmailJaExisteAsync(request.Email)).ThrowsAsync(new Exception("Erro de banco"));

            var response = await _handler.Handle(request);

            response.Sucesso.Should().BeFalse();
            response.AlunoId.Should().Be(Guid.Empty);
            response.Erro.Should().Be("Erro de banco");
        }
    }
}
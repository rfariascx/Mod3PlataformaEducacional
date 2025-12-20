using System;
using System.Threading.Tasks;
using BC.Alunos;
using FluentAssertions;
using Moq;
using Xunit;

namespace BC.Alunos.Tests
{
    public class MatricularAlunoHandlerTests
    {
        private readonly Mock<IAlunoRepositorio> _alunoRepositorioMock;
        private readonly Mock<IMatriculaRepositorio> _matriculaRepositorioMock;
        private readonly MatricularAlunoHandler _handler;

        public MatricularAlunoHandlerTests()
        {
            _alunoRepositorioMock = new Mock<IAlunoRepositorio>();
            _matriculaRepositorioMock = new Mock<IMatriculaRepositorio>();
            _handler = new MatricularAlunoHandler(_alunoRepositorioMock.Object, _matriculaRepositorioMock.Object);
        }

        [Fact]
        public async Task Handle_DeveRetornarSucesso_QuandoAlunoExisteENaoEstaMatriculado()
        {
            // Arrange
            var alunoId = Guid.NewGuid();
            var cursoId = Guid.NewGuid();
            var request = new MatricularAlunoRequest(alunoId, cursoId);
            var aluno = new Aluno("João Silva", "joao@example.com");
            var matricula = aluno.MatricularEmCurso(cursoId);

            _alunoRepositorioMock.Setup(r => r.ObterPorIdAsync(alunoId)).ReturnsAsync(aluno);
            _matriculaRepositorioMock.Setup(r => r.AlunoJaMatriculadoNoCursoAsync(alunoId, cursoId)).ReturnsAsync(false);
            _matriculaRepositorioMock.Setup(r => r.AdicionarAsync(It.IsAny<Matricula>())).Returns(Task.CompletedTask);
            _alunoRepositorioMock.Setup(r => r.AtualizarAsync(aluno)).Returns(Task.CompletedTask);

            // Act
            var response = await _handler.Handle(request);

            // Assert
            response.Sucesso.Should().BeTrue();
            response.Status.Should().Be("Sucesso");
            response.MatriculaId.Should().NotBe(Guid.Empty);
            response.Erro.Should().BeNull();
            _matriculaRepositorioMock.Verify(r => r.AdicionarAsync(It.IsAny<Matricula>()), Times.Once);
            _alunoRepositorioMock.Verify(r => r.AtualizarAsync(aluno), Times.Once);
        }

        [Fact]
        public async Task Handle_DeveRetornarFalha_QuandoAlunoNaoEncontrado()
        {
            // Arrange
            var alunoId = Guid.NewGuid();
            var cursoId = Guid.NewGuid();
            var request = new MatricularAlunoRequest(alunoId, cursoId);

            _alunoRepositorioMock.Setup(r => r.ObterPorIdAsync(alunoId)).ReturnsAsync((Aluno)null);

            // Act
            var response = await _handler.Handle(request);

            // Assert
            response.Sucesso.Should().BeFalse();
            response.Status.Should().Be("Falha");
            response.MatriculaId.Should().Be(Guid.Empty);
            response.Erro.Should().Be("Aluno não encontrado.");
        }

        [Fact]
        public async Task Handle_DeveRetornarFalha_QuandoAlunoJaMatriculado()
        {
            // Arrange
            var alunoId = Guid.NewGuid();
            var cursoId = Guid.NewGuid();
            var request = new MatricularAlunoRequest(alunoId, cursoId);
            var aluno = new Aluno("João Silva", "joao@example.com");

            _alunoRepositorioMock.Setup(r => r.ObterPorIdAsync(alunoId)).ReturnsAsync(aluno);
            _matriculaRepositorioMock.Setup(r => r.AlunoJaMatriculadoNoCursoAsync(alunoId, cursoId)).ReturnsAsync(true);

            // Act
            var response = await _handler.Handle(request);

            // Assert
            response.Sucesso.Should().BeFalse();
            response.Status.Should().Be("Falha");
            response.MatriculaId.Should().Be(Guid.Empty);
            response.Erro.Should().Be("Aluno já matriculado neste curso.");
        }

        [Fact]
        public async Task Handle_DeveRetornarFalha_QuandoExcecaoOcorrer()
        {
            // Arrange
            var alunoId = Guid.NewGuid();
            var cursoId = Guid.NewGuid();
            var request = new MatricularAlunoRequest(alunoId, cursoId);
            var aluno = new Aluno("João Silva", "joao@example.com");

            _alunoRepositorioMock.Setup(r => r.ObterPorIdAsync(alunoId)).ReturnsAsync(aluno);
            _matriculaRepositorioMock.Setup(r => r.AlunoJaMatriculadoNoCursoAsync(alunoId, cursoId)).ReturnsAsync(false);
            _matriculaRepositorioMock.Setup(r => r.AdicionarAsync(It.IsAny<Matricula>())).ThrowsAsync(new Exception("Erro ao salvar"));

            // Act
            var response = await _handler.Handle(request);

            // Assert
            response.Sucesso.Should().BeFalse();
            response.Status.Should().Be("Falha");
            response.MatriculaId.Should().Be(Guid.Empty);
            response.Erro.Should().Be("Erro ao salvar");
        }
    }
}
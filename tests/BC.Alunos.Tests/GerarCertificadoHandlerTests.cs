using System;
using System.Threading.Tasks;
using BC.Alunos;
using FluentAssertions;
using Moq;
using Xunit;

namespace BC.Alunos.Tests
{
    public class GerarCertificadoHandlerTests
    {
        private readonly Mock<IAlunoRepositorio> _alunoRepositorioMock;
        private readonly Mock<IMatriculaRepositorio> _matriculaRepositorioMock;
        private readonly GerarCertificadoHandler _handler;

        public GerarCertificadoHandlerTests()
        {
            _alunoRepositorioMock = new Mock<IAlunoRepositorio>();
            _matriculaRepositorioMock = new Mock<IMatriculaRepositorio>();
            _handler = new GerarCertificadoHandler(_alunoRepositorioMock.Object, _matriculaRepositorioMock.Object);
        }

        [Fact]
        public async Task Handle_DeveRetornarSucesso_QuandoTodasCondicoesAtendidas()
        {
            // Arrange
            var alunoId = Guid.NewGuid();
            var cursoId = Guid.NewGuid();
            var cursoNome = "Curso de C#";
            var aluno = new Aluno("João Silva", "joao@example.com");
            var matricula = aluno.MatricularEmCurso(cursoId);
            matricula.ConfirmarPagamento();
            matricula.ConcluirCurso();
            var request = new GerarCertificadoRequest(alunoId, matricula.Id, cursoNome);

            _alunoRepositorioMock.Setup(r => r.ObterPorIdAsync(alunoId)).ReturnsAsync(aluno);
            _matriculaRepositorioMock.Setup(r => r.ObterPorIdAsync(matricula.Id)).ReturnsAsync(matricula);
            _alunoRepositorioMock.Setup(r => r.AtualizarAsync(aluno)).Returns(Task.CompletedTask);

            // Act
            var response = await _handler.Handle(request);

            // Assert
            response.Sucesso.Should().BeTrue();
            response.CertificadoId.Should().NotBe(Guid.Empty);
            response.CodigoVerificacao.Should().NotBeNullOrEmpty();
            response.Erro.Should().BeNull();
            _alunoRepositorioMock.Verify(r => r.AtualizarAsync(aluno), Times.Once);
        }

        [Fact]
        public async Task Handle_DeveRetornarFalha_QuandoAlunoNaoEncontrado()
        {
            // Arrange
            var alunoId = Guid.NewGuid();
            var matriculaId = Guid.NewGuid();
            var cursoNome = "Curso de C#";
            var request = new GerarCertificadoRequest(alunoId, matriculaId, cursoNome);

            _alunoRepositorioMock.Setup(r => r.ObterPorIdAsync(alunoId)).ReturnsAsync((Aluno)null);

            // Act
            var response = await _handler.Handle(request);

            // Assert
            response.Sucesso.Should().BeFalse();
            response.CertificadoId.Should().Be(Guid.Empty);
            response.CodigoVerificacao.Should().BeEmpty();
            response.Erro.Should().Be("Aluno não encontrado.");
        }

        [Fact]
        public async Task Handle_DeveRetornarFalha_QuandoMatriculaNaoEncontrada()
        {
            // Arrange
            var alunoId = Guid.NewGuid();
            var matriculaId = Guid.NewGuid();
            var cursoNome = "Curso de C#";
            var request = new GerarCertificadoRequest(alunoId, matriculaId, cursoNome);
            var aluno = new Aluno("João Silva", "joao@example.com");

            _alunoRepositorioMock.Setup(r => r.ObterPorIdAsync(alunoId)).ReturnsAsync(aluno);
            _matriculaRepositorioMock.Setup(r => r.ObterPorIdAsync(matriculaId)).ReturnsAsync((Matricula)null);

            // Act
            var response = await _handler.Handle(request);

            // Assert
            response.Sucesso.Should().BeFalse();
            response.CertificadoId.Should().Be(Guid.Empty);
            response.CodigoVerificacao.Should().BeEmpty();
            response.Erro.Should().Be("Matrícula não encontrada.");
        }

        [Fact]
        public async Task Handle_DeveRetornarFalha_QuandoCursoNaoConcluido()
        {
            // Arrange
            var alunoId = Guid.NewGuid();
            var cursoId = Guid.NewGuid();
            var cursoNome = "Curso de C#";
            var aluno = new Aluno("João Silva", "joao@example.com");
            var matricula = aluno.MatricularEmCurso(cursoId);
            matricula.ConfirmarPagamento(); // Ativa, mas não concluída
            var request = new GerarCertificadoRequest(alunoId, matricula.Id, cursoNome);

            _alunoRepositorioMock.Setup(r => r.ObterPorIdAsync(alunoId)).ReturnsAsync(aluno);
            _matriculaRepositorioMock.Setup(r => r.ObterPorIdAsync(matricula.Id)).ReturnsAsync(matricula);

            // Act
            var response = await _handler.Handle(request);

            // Assert
            response.Sucesso.Should().BeFalse();
            response.CertificadoId.Should().Be(Guid.Empty);
            response.CodigoVerificacao.Should().BeEmpty();
            response.Erro.Should().Be("Curso não concluído.");
        }

        [Fact]
        public async Task Handle_DeveRetornarFalha_QuandoExcecaoOcorrer()
        {
            // Arrange
            var alunoId = Guid.NewGuid();
            var cursoId = Guid.NewGuid();
            var cursoNome = "Curso de C#";
            var aluno = new Aluno("João Silva", "joao@example.com");
            var matricula = aluno.MatricularEmCurso(cursoId);
            matricula.ConfirmarPagamento();
            matricula.ConcluirCurso();
            var request = new GerarCertificadoRequest(alunoId, matricula.Id, cursoNome);

            _alunoRepositorioMock.Setup(r => r.ObterPorIdAsync(alunoId)).ReturnsAsync(aluno);
            _matriculaRepositorioMock.Setup(r => r.ObterPorIdAsync(matricula.Id)).ReturnsAsync(matricula);
            _alunoRepositorioMock.Setup(r => r.AtualizarAsync(aluno)).ThrowsAsync(new Exception("Erro ao atualizar"));

            // Act
            var response = await _handler.Handle(request);

            // Assert
            response.Sucesso.Should().BeFalse();
            response.CertificadoId.Should().Be(Guid.Empty);
            response.CodigoVerificacao.Should().BeEmpty();
            response.Erro.Should().Be("Erro ao atualizar");
        }
    }
}
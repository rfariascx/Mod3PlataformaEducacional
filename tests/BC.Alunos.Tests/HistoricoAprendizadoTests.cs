using System;
using BC.Alunos;
using FluentAssertions;
using Xunit;

namespace BC.Alunos.Tests.Domain
{
    public class HistoricoAprendizadoTests
    {
        [Fact]
        public void Deve_Criar_Historico_Aprendizado()
        {
            var matriculaId = Guid.NewGuid();
            var aulaId = Guid.NewGuid();
            var tempoEmMinutos = 45;

            var historico = new HistoricoAprendizado(matriculaId, aulaId, tempoEmMinutos);

            historico.Should().NotBeNull();
            historico.MatriculaId.Should().Be(matriculaId);
            historico.AulaId.Should().Be(aulaId);
            historico.TempoEmMinutos.Should().Be(tempoEmMinutos);
            historico.DataConclusao.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        }

        [Fact]
        public void Nao_Deve_Aceitar_Tempo_Negativo()
        {
            var matriculaId = Guid.NewGuid();
            var aulaId = Guid.NewGuid();

            var act = () => new HistoricoAprendizado(matriculaId, aulaId, -10);

            act.Should().Throw<ArgumentException>()
                .WithMessage("Tempo em minutos não pode ser negativo.*");
        }
    }
}

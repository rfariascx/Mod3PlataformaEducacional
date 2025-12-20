using System;
using Xunit;
using BC.Conteudo.Events;

namespace BC.Conteudo.Tests
{
    public class CursoCriadoEventTests
    {
        [Fact]
        public void DeveCriarEventoComSucesso()
        {
            var cursoId = Guid.NewGuid();
            var nome = "Curso Teste";
            var cargaHoraria = 40;

            var evento = new CursoCriadoEvent(cursoId, nome, cargaHoraria);

            Assert.NotEqual(Guid.Empty, evento.EventId);
            Assert.True(evento.OcurredAt <= DateTime.UtcNow);
            Assert.Equal(cursoId, evento.CursoId);
            Assert.Equal(nome, evento.Nome);
            Assert.Equal(cargaHoraria, evento.CargaHoraria);
        }
    }
}
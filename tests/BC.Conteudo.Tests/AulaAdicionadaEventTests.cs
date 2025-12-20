using System;
using Xunit;
using BC.Conteudo.Events;

namespace BC.Conteudo.Tests
{
    public class AulaAdicionadaEventTests
    {
        [Fact]
        public void DeveCriarEventoComSucesso()
        {
            var cursoId = Guid.NewGuid();
            var aulaId = Guid.NewGuid();
            var titulo = "Aula Teste";

            var evento = new AulaAdicionadaEvent(cursoId, aulaId, titulo);

            Assert.NotEqual(Guid.Empty, evento.EventId);
            Assert.True(evento.OcurredAt <= DateTime.UtcNow);
            Assert.Equal(cursoId, evento.CursoId);
            Assert.Equal(aulaId, evento.AulaId);
            Assert.Equal(titulo, evento.Titulo);
        }
    }
}
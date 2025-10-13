using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;
using BC.Conteudo;

namespace BC.Conteudo.Tests
{
    public class ConteudoProgramaticoTests
    {
        [Fact]
        public void DeveCriarConteudoComTopicos()
        {
            var topicos = new[] { "Introdução", "Entidades", "Agregados" };
            var conteudo = new ConteudoProgramatico("Curso DDD", topicos);

            Assert.Equal("Curso DDD", conteudo.DescricaoGeral);
            Assert.Equal(3, conteudo.Topicos.Count);
            Assert.Equal("Introdução;Entidades;Agregados", conteudo.TopicosConcatenados);
        }

        [Fact]
        public void DevePermitirTopicosVazios()
        {
            var conteudo = new ConteudoProgramatico("Curso vazio", Enumerable.Empty<string>());

            Assert.Equal("Curso vazio", conteudo.DescricaoGeral);
            Assert.Empty(conteudo.Topicos);
            Assert.Equal(string.Empty, conteudo.TopicosConcatenados);
        }

        [Fact]
        public void NaoDevePermitirTopicosNulos()
        {
            var ex = Assert.Throws<ArgumentNullException>(() =>
                new ConteudoProgramatico("Curso com erro", null!));

            Assert.Equal("topicos", ex.ParamName);
        }
    }
}

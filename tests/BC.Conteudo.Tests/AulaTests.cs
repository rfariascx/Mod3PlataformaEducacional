using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BC.Conteudo.Tests
{
    public class AulaTests
    {
         [Fact]
        public void DeveCriarAulaComSucesso()
        {
            var aula = new Aula(" Introdução ao DDD ", "https://meu-material.com/slide1");
            Assert.Equal("Introdução ao DDD", aula.Titulo);
            Assert.Equal("https://meu-material.com/slide1", aula.MaterialUrl);
            Assert.NotEqual(Guid.Empty, aula.Id);
        }

        [Fact]
        public void NaoDeveCriarAulaComTituloVazio()
        {
            var ex = Assert.Throws<ArgumentException>(() => new Aula("", null));
            Assert.Contains("Título da aula não pode ser vazio.", ex.Message);
            Assert.Equal("titulo", ex.ParamName);
        }

        [Fact]
        public void NaoDeveCriarAulaComTituloApenasEspacos()
        {
            var ex = Assert.Throws<ArgumentException>(() => new Aula("   ", null));
            Assert.Contains("Título da aula não pode ser vazio.", ex.Message);
            Assert.Equal("titulo", ex.ParamName);
        }

        [Fact]
        public void DeveCriarAulaComMaterialUrlNulo()
        {
            var aula = new Aula("Aula sem material", null);
            Assert.Equal("Aula sem material", aula.Titulo);
            Assert.Null(aula.MaterialUrl);
        }

        [Fact]
        public void DeveTrimarTitulo()
        {
            var aula = new Aula("  Título com espaços  ", "url");
            Assert.Equal("Título com espaços", aula.Titulo);
        }
        
    }
}
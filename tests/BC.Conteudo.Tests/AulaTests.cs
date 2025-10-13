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
        
    }
}
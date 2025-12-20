using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;
using BC.Conteudo;

namespace BC.Conteudo.Tests
{
    public class CursoTests
    {
        [Fact]
        public void DeveCriarCursoComSucesso()
        {
            var conteudo = new ConteudoProgramatico("Descrição", new[] { "Tópico 1" });
            var curso = new Curso("Curso de Teste", "Descrição do curso", 40, conteudo);

            Assert.NotEqual(Guid.Empty, curso.Id);
            Assert.Equal("Curso de Teste", curso.Nome);
            Assert.Equal("Descrição do curso", curso.Descricao);
            Assert.Equal(40, curso.CargaHoraria);
            Assert.Equal(conteudo, curso.ConteudoProgramatico);
            Assert.Empty(curso.Aulas);
        }

        [Fact]
        public void DeveCriarCursoSemConteudoProgramatico()
        {
            var curso = new Curso("Curso Básico", "Descrição", 20);

            Assert.NotNull(curso.ConteudoProgramatico);
            Assert.Equal("Conteúdo do curso: Curso Básico", curso.ConteudoProgramatico.DescricaoGeral);
            Assert.Single(curso.ConteudoProgramatico.Topicos);
            Assert.Equal("Introdução", curso.ConteudoProgramatico.Topicos.First());
        }

        [Fact]
        public void NaoDeveCriarCursoComNomeVazio()
        {
            var ex = Assert.Throws<ArgumentException>(() => new Curso("", "Descrição", 40));
            Assert.Contains("Nome do curso não pode ser vazio", ex.Message);
        }

        [Fact]
        public void NaoDeveCriarCursoComDescricaoVazia()
        {
            var ex = Assert.Throws<ArgumentNullException>(() => new Curso("Nome", "", 40));
            Assert.Contains("Descrição do curso não pode ser nula", ex.Message);
        }

        [Fact]
        public void NaoDeveCriarCursoComCargaHorariaInvalida()
        {
            var ex = Assert.Throws<ArgumentException>(() => new Curso("Nome", "Descrição", 0));
            Assert.Contains("Carga horária deve ser maior que zero", ex.Message);
        }

        [Fact]
        public void DeveAdicionarAulaComSucesso()
        {
            var curso = new Curso("Curso", "Desc", 10);
            var aula = new Aula("Aula 1", "url");

            curso.AdicionarAula(aula);

            Assert.Single(curso.Aulas);
            Assert.Equal("Aula 1", curso.Aulas.First().Titulo);
        }

        [Fact]
        public void NaoDeveAdicionarAulaNula()
        {
            var curso = new Curso("Curso", "Desc", 10);

            var ex = Assert.Throws<ArgumentNullException>(() => curso.AdicionarAula(null!));
            Assert.Equal("aula", ex.ParamName);
        }

        [Fact]
        public void NaoDeveAdicionarAulaComTituloDuplicado()
        {
            var curso = new Curso("Curso", "Desc", 10);
            var aula1 = new Aula("Aula 1", "url1");
            var aula2 = new Aula("Aula 1", "url2");

            curso.AdicionarAula(aula1);

            var ex = Assert.Throws<ArgumentException>(() => curso.AdicionarAula(aula2));
            Assert.Contains("Já existe uma aula com esse título", ex.Message);
        }
    }

    public class CursoTestsHelper
    {
        public Guid Id { get; private set; }
        public string Nome { get; private set; }
        public string Descricao { get; private set; }
        public int CargaHoraria { get; private set; }
        public ConteudoProgramatico? ConteudoProgramatico { get; private set; }

        private readonly List<Aula> _aulas = new();
        public IReadOnlyCollection<Aula> Aulas => _aulas;

        public CursoTestsHelper(string nome, string descricao, int cargaHoraria, ConteudoProgramatico? conteudoProgramatico = null)
        {
            if (string.IsNullOrWhiteSpace(nome))
                throw new ArgumentException("Nome do curso não pode ser vazio.", nameof(nome));

            if (string.IsNullOrWhiteSpace(descricao))
                throw new ArgumentNullException(nameof(descricao), "Descrição do curso não pode ser nula.");

            if (cargaHoraria <= 0)
                throw new ArgumentException("Carga horária deve ser maior que zero.", nameof(cargaHoraria));

            Id = Guid.NewGuid();
            Nome = nome.Trim();
            Descricao = descricao.Trim();
            CargaHoraria = cargaHoraria;
            ConteudoProgramatico = conteudoProgramatico;
        }

        public void AdicionarAula(Aula aula)
        {
            if (aula is null)
                throw new ArgumentNullException(nameof(aula));

            if (_aulas.Any(a => a.Titulo == aula.Titulo))
                throw new ArgumentException("Já existe uma aula com esse título.");

            _aulas.Add(aula);
        }
    }
}

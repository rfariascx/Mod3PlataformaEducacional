using System;
using System.Collections.Generic;
using System.Linq;

namespace BC.Conteudo
{
    public class Curso
    {
        private Curso()
        {
            Nome = string.Empty;
            Descricao = string.Empty;
            ConteudoProgramatico = null!;
            Aulas = new List<Aula>();
        }

        public Guid Id { get; private set; }
        public string Nome { get; private set; }
        public string Descricao { get; private set; }
        public int CargaHoraria { get; private set; }
        public List<Aula> Aulas { get; private set; }
        public ConteudoProgramatico ConteudoProgramatico { get; private set; }

        public Curso(string nome, string descricao, int cargaHoraria, ConteudoProgramatico? conteudoProgramatico = null)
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
            ConteudoProgramatico = conteudoProgramatico ?? 
                new ConteudoProgramatico($"Conteúdo do curso: {nome}", new[] { "Introdução" });
            Aulas = new List<Aula>();
        }

        public void AdicionarAula(Aula aula)
        {
            if (aula is null)
                throw new ArgumentNullException(nameof(aula));

            if (Aulas.Any(a => a.Titulo == aula.Titulo))
                throw new ArgumentException("Já existe uma aula com esse título.");

            Aulas.Add(aula);
        }
    }
}

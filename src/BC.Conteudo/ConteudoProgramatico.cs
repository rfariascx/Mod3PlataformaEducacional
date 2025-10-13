using System;
using System.Collections.Generic;
using System.Linq;

namespace BC.Conteudo
{
    public class ConteudoProgramatico
    {
        public string DescricaoGeral { get; private set; }
        public List<string> Topicos { get; private set; }

        private ConteudoProgramatico()
        {
            DescricaoGeral = string.Empty;
            Topicos = new List<string>();
        }

        public ConteudoProgramatico(string descricaoGeral, IEnumerable<string> topicos)
        {
            if (topicos == null)
                throw new ArgumentNullException(nameof(topicos));

            DescricaoGeral = descricaoGeral;
            Topicos = topicos.ToList();
        }

        public string TopicosConcatenados => string.Join(";", Topicos);
    }
}

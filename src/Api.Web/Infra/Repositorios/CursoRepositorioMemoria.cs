using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using BC.Conteudo;

namespace Api.Web.Infra.Repositorios
{
    public class CursoRepositorioMemoria : ICursoRepositorio
    {
        private readonly List<Curso> _cursos = new();

        public Task AdicionarAsync(Curso curso, CancellationToken ct = default)
        {
            _cursos.Add(curso);
            return Task.CompletedTask;
        }

        public Task AtualizarAsync(Guid cursoId, Aula novaAula, CancellationToken ct = default)
        {
            var curso = _cursos.FirstOrDefault(c => c.Id == cursoId);
            if (curso == null)
                throw new InvalidOperationException("Curso não encontrado.");

            var existe = curso.Aulas.Any(a => a.Titulo == novaAula.Titulo);
            if (!existe)
                curso.AdicionarAula(novaAula);

            return Task.CompletedTask;
        }

        public Task<Curso?> ObterPorIdAsync(Guid id, CancellationToken ct = default)
        {
            var curso = _cursos.FirstOrDefault(c => c.Id == id);
            return Task.FromResult(curso);
        }
    }
}

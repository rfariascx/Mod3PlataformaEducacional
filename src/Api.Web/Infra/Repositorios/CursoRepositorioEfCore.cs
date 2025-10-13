using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Api.Web.Infra.Persistencia;
using BC.Conteudo;
using Microsoft.EntityFrameworkCore;

namespace Api.Web.Infra.Repositorios
{
    public class CursoRepositorioEfCore : ICursoRepositorio
    {
        private readonly EduDbContext _db;

        public CursoRepositorioEfCore(EduDbContext db)
        {
            _db = db;
        }

        public async Task AdicionarAsync(Curso curso, CancellationToken ct = default)
        {
            await _db.Cursos.AddAsync(curso, ct);
            await _db.SaveChangesAsync(ct);
        }

        public async Task AtualizarAsync(Guid cursoId, Aula novaAula, CancellationToken ct = default)
        {
            // Carrega curso e aulas do banco
            var cursoBanco = await _db.Cursos
                .Include(c => c.Aulas)
                .FirstOrDefaultAsync(c => c.Id == cursoId, ct);

            if (cursoBanco is null)
                throw new InvalidOperationException("Curso não encontrado para atualização.");

            
            var existe = cursoBanco.Aulas.Any(a => a.Titulo == novaAula.Titulo);
            if (existe)
                return;

            
            _db.Entry(cursoBanco).State = EntityState.Unchanged;
            _db.Entry(novaAula).State = EntityState.Added;

            cursoBanco.Aulas.Add(novaAula);

            await _db.SaveChangesAsync(ct);
        }

        public Task AtualizarAsync(Curso curso, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public Task<Curso?> ObterPorIdAsync(Guid id, CancellationToken ct = default)
            => _db.Cursos
                .Include(c => c.Aulas)
                .FirstOrDefaultAsync(c => c.Id == id, ct);
    }
}

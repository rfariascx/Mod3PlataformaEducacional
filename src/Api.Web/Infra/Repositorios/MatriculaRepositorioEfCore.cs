using BC.Alunos;
using Api.Web.Infra.Persistencia;
using Microsoft.EntityFrameworkCore;

namespace Api.Web.Infra.Repositorios
{
    public class MatriculaRepositorioEfCore : IMatriculaRepositorio
    {
        private readonly EduDbContext _context;

        public MatriculaRepositorioEfCore(EduDbContext context)
        {
            _context = context;
        }

        public async Task<Matricula?> ObterPorIdAsync(Guid id)
        {
            return await _context.Matriculas.FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task<IEnumerable<Matricula>> ObterPorAlunoAsync(Guid alunoId)
        {
            return await _context.Matriculas
                .Where(m => m.AlunoId == alunoId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Matricula>> ObterPorCursoAsync(Guid cursoId)
        {
            return await _context.Matriculas
                .Where(m => m.CursoId == cursoId)
                .ToListAsync();
        }

        public async Task AdicionarAsync(Matricula matricula)
        {
            await _context.Matriculas.AddAsync(matricula);
            await _context.SaveChangesAsync();
        }

        public async Task AtualizarAsync(Matricula matricula)
        {
            _context.Matriculas.Update(matricula);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> AlunoJaMatriculadoNoCursoAsync(Guid alunoId, Guid cursoId)
        {
            return await _context.Matriculas
                .AnyAsync(m => m.AlunoId == alunoId && m.CursoId == cursoId);
        }
    }
}

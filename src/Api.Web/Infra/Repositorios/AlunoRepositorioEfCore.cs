using BC.Alunos;
using Api.Web.Infra.Persistencia;
using Microsoft.EntityFrameworkCore;

namespace Api.Web.Infra.Repositorios
{
    public class AlunoRepositorioEfCore : IAlunoRepositorio
    {
        private readonly EduDbContext _context;

        public AlunoRepositorioEfCore(EduDbContext context)
        {
            _context = context;
        }

        public async Task<Aluno?> ObterPorIdAsync(Guid id)
        {
            return await _context.Alunos
                .Include(a => a.Matriculas)
                .Include(a => a.Certificados)
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<Aluno?> ObterPorEmailAsync(string email)
        {
            return await _context.Alunos
                .Include(a => a.Matriculas)
                .Include(a => a.Certificados)
                .FirstOrDefaultAsync(a => a.Email == email);
        }

        public async Task AdicionarAsync(Aluno aluno)
        {
            await _context.Alunos.AddAsync(aluno);
            await _context.SaveChangesAsync();
        }

        public async Task AtualizarAsync(Aluno aluno)
        {
            _context.Alunos.Update(aluno);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> EmailJaExisteAsync(string email)
        {
            return await _context.Alunos.AnyAsync(a => a.Email == email);
        }
    }
}

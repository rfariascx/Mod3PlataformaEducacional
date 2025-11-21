using System;
using System.Threading.Tasks;

namespace BC.Alunos
{
    public interface IAlunoRepositorio
    {
        Task<Aluno?> ObterPorIdAsync(Guid id);
        Task<Aluno?> ObterPorEmailAsync(string email);
        Task AdicionarAsync(Aluno aluno);
        Task AtualizarAsync(Aluno aluno);
        Task<bool> EmailJaExisteAsync(string email);
    }
}

using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BC.Alunos
{
    public interface IMatriculaRepositorio
    {
        Task<Matricula?> ObterPorIdAsync(Guid id);
        Task<IEnumerable<Matricula>> ObterPorAlunoAsync(Guid alunoId);
        Task<IEnumerable<Matricula>> ObterPorCursoAsync(Guid cursoId);
        Task AdicionarAsync(Matricula matricula);
        Task AtualizarAsync(Matricula matricula);
        Task<bool> AlunoJaMatriculadoNoCursoAsync(Guid alunoId, Guid cursoId);
    }
}

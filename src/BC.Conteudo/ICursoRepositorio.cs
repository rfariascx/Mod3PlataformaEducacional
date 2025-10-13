using System;
using System.Threading;
using System.Threading.Tasks;

namespace BC.Conteudo
{
    public interface ICursoRepositorio
    {
        Task AdicionarAsync(Curso curso, CancellationToken ct = default);
        Task<Curso?> ObterPorIdAsync(Guid id, CancellationToken ct = default);
        Task AtualizarAsync(Guid cursoId, Aula novaAula, CancellationToken ct = default);
    }
}

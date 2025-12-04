using System;
using System.Threading.Tasks;

namespace BC.Pagamentos
{
    public interface IPagamentoRepositorio
    {
        Task<Pagamento?> ObterPorIdAsync(Guid id);
        Task<Pagamento?> ObterPorMatriculaAsync(Guid matriculaId);
        Task AdicionarAsync(Pagamento pagamento);
        Task AtualizarAsync(Pagamento pagamento);
    }
}

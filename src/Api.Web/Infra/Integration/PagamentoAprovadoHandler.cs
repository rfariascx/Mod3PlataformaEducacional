using System.Threading.Tasks;
using BC.Pagamentos.Events;
using BC.Alunos;
using BlocosDeConstrucao.DomainEvents;

namespace Api.Web.Infra.Integration
{
    public class PagamentoAprovadoHandler : IDomainEventHandler<PagamentoAprovadoEvent>
    {
        private readonly IMatriculaRepositorio _matriculaRepositorio;

        public PagamentoAprovadoHandler(IMatriculaRepositorio matriculaRepositorio)
        {
            _matriculaRepositorio = matriculaRepositorio;
        }

        public async Task Handle(PagamentoAprovadoEvent domainEvent)
        {
            var matricula = await _matriculaRepositorio.ObterPorIdAsync(domainEvent.MatriculaId);
            
            if (matricula != null && matricula.Status == StatusMatricula.PendentePagamento)
            {
                matricula.ConfirmarPagamento();
                await _matriculaRepositorio.AtualizarAsync(matricula);
            }
        }
    }
}

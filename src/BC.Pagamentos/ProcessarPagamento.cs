using System;
using System.Threading.Tasks;
using BlocosDeConstrucao.DomainEvents;
using BC.Pagamentos.Events;

namespace BC.Pagamentos
{
    public record ProcessarPagamentoRequest(Guid MatriculaId, decimal Valor, string NumeroCartao, string NomeTitular, int MesValidade, int AnoValidade);

    public record ProcessarPagamentoResponse(Guid PagamentoId, StatusPagamento Status, string? Erro = null)
    {
        public bool Sucesso => string.IsNullOrEmpty(Erro);
    }

    public class ProcessarPagamentoHandler
    {
        private readonly IPagamentoRepositorio _repositorio;
        private readonly IDomainEventDispatcher _eventDispatcher;

        public ProcessarPagamentoHandler(IPagamentoRepositorio repositorio, IDomainEventDispatcher eventDispatcher)
        {
            _repositorio = repositorio;
            _eventDispatcher = eventDispatcher;
        }

        public async Task<ProcessarPagamentoResponse> Handle(ProcessarPagamentoRequest request)
        {
            try
            {
                var pagamentoExistente = await _repositorio.ObterPorMatriculaAsync(request.MatriculaId);
                if (pagamentoExistente != null && pagamentoExistente.Status == StatusPagamento.Aprovado)
                    return new ProcessarPagamentoResponse(Guid.Empty, StatusPagamento.Aprovado, "Matrícula já possui pagamento aprovado.");

                var dadosCartao = new DadosCartao(request.NumeroCartao, request.NomeTitular, request.MesValidade, request.AnoValidade);
                var pagamento = new Pagamento(request.MatriculaId, request.Valor, dadosCartao);

                pagamento.Processar();
                
                // Simulação: aprovação automática para valores < 1000
                if (request.Valor < 1000)
                {
                    pagamento.Aprovar();
                }
                else
                {
                    pagamento.Recusar("Valor acima do limite aprovado automaticamente.");
                }

                await _repositorio.AdicionarAsync(pagamento);

                // Publicar evento se aprovado
                if (pagamento.Status == StatusPagamento.Aprovado)
                {
                    var evento = new PagamentoAprovadoEvent(pagamento.Id, pagamento.MatriculaId, pagamento.Valor);
                    await _eventDispatcher.Dispatch(evento);
                }

                return new ProcessarPagamentoResponse(pagamento.Id, pagamento.Status);
            }
            catch (Exception ex)
            {
                return new ProcessarPagamentoResponse(Guid.Empty, StatusPagamento.Pendente, ex.Message);
            }
        }
    }
}

using System;

namespace BC.Pagamentos
{
    public class Pagamento
    {
        public Guid Id { get; private set; }
        public Guid MatriculaId { get; private set; }
        public decimal Valor { get; private set; }
        public DadosCartao DadosCartao { get; private set; }
        public StatusPagamento Status { get; private set; }
        public DateTime DataCriacao { get; private set; }
        public DateTime? DataProcessamento { get; private set; }
        public string? MotivoRecusa { get; private set; }

        protected Pagamento() 
        { 
            DadosCartao = null!;
        }

        public Pagamento(Guid matriculaId, decimal valor, DadosCartao dadosCartao)
        {
            if (matriculaId == Guid.Empty)
                throw new ArgumentException("Matrícula é obrigatória.", nameof(matriculaId));

            if (valor <= 0)
                throw new ArgumentException("Valor do pagamento deve ser maior que zero.", nameof(valor));

            if (dadosCartao == null)
                throw new ArgumentNullException(nameof(dadosCartao));

            if (dadosCartao.EstaVencido())
                throw new ArgumentException("Cartão está vencido.", nameof(dadosCartao));

            Id = Guid.NewGuid();
            MatriculaId = matriculaId;
            Valor = valor;
            DadosCartao = dadosCartao;
            Status = StatusPagamento.Pendente;
            DataCriacao = DateTime.UtcNow;
        }

        public void Processar()
        {
            if (Status != StatusPagamento.Pendente)
                throw new InvalidOperationException("Apenas pagamentos pendentes podem ser processados.");

            Status = StatusPagamento.Processando;
        }

        public void Aprovar()
        {
            if (Status != StatusPagamento.Processando)
                throw new InvalidOperationException("Apenas pagamentos em processamento podem ser aprovados.");

            Status = StatusPagamento.Aprovado;
            DataProcessamento = DateTime.UtcNow;
        }

        public void Recusar(string motivo)
        {
            if (Status != StatusPagamento.Processando)
                throw new InvalidOperationException("Apenas pagamentos em processamento podem ser recusados.");

            if (string.IsNullOrWhiteSpace(motivo))
                throw new ArgumentException("Motivo da recusa é obrigatório.", nameof(motivo));

            Status = StatusPagamento.Recusado;
            MotivoRecusa = motivo;
            DataProcessamento = DateTime.UtcNow;
        }

        public void Cancelar()
        {
            if (Status == StatusPagamento.Aprovado || Status == StatusPagamento.Estornado)
                throw new InvalidOperationException("Pagamentos aprovados ou estornados não podem ser cancelados.");

            Status = StatusPagamento.Cancelado;
        }

        public void Estornar()
        {
            if (Status != StatusPagamento.Aprovado)
                throw new InvalidOperationException("Apenas pagamentos aprovados podem ser estornados.");

            Status = StatusPagamento.Estornado;
        }
    }
}

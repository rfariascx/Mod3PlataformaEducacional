using System;
using BlocosDeConstrucao.DomainEvents;

namespace BC.Pagamentos.Events
{
    public class PagamentoAprovadoEvent : IDomainEvent
    {
        public Guid EventId { get; }
        public DateTime OcurredAt { get; }
        public Guid PagamentoId { get; }
        public Guid MatriculaId { get; }
        public decimal Valor { get; }

        public PagamentoAprovadoEvent(Guid pagamentoId, Guid matriculaId, decimal valor)
        {
            EventId = Guid.NewGuid();
            OcurredAt = DateTime.UtcNow;
            PagamentoId = pagamentoId;
            MatriculaId = matriculaId;
            Valor = valor;
        }
    }
}

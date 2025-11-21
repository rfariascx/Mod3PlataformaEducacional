using System;
using BlocosDeConstrucao.DomainEvents;

namespace BC.Conteudo.Events
{
    public class AulaAdicionadaEvent : IDomainEvent
    {
        public Guid EventId { get; }
        public DateTime OcurredAt { get; }
        public Guid CursoId { get; }
        public Guid AulaId { get; }
        public string Titulo { get; }

        public AulaAdicionadaEvent(Guid cursoId, Guid aulaId, string titulo)
        {
            EventId = Guid.NewGuid();
            OcurredAt = DateTime.UtcNow;
            CursoId = cursoId;
            AulaId = aulaId;
            Titulo = titulo;
        }
    }
}

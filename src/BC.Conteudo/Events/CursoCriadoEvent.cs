using System;
using BlocosDeConstrucao.DomainEvents;

namespace BC.Conteudo.Events
{
    public class CursoCriadoEvent : IDomainEvent
    {
        public Guid EventId { get; }
        public DateTime OcurredAt { get; }
        public Guid CursoId { get; }
        public string Nome { get; }
        public int CargaHoraria { get; }

        public CursoCriadoEvent(Guid cursoId, string nome, int cargaHoraria)
        {
            EventId = Guid.NewGuid();
            OcurredAt = DateTime.UtcNow;
            CursoId = cursoId;
            Nome = nome;
            CargaHoraria = cargaHoraria;
        }
    }
}

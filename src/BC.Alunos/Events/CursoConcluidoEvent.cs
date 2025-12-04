using System;
using BlocosDeConstrucao.DomainEvents;

namespace BC.Alunos.Events
{
    public class CursoConcluidoEvent : IDomainEvent
    {
        public Guid EventId { get; }
        public DateTime OcurredAt { get; }
        public Guid MatriculaId { get; }
        public Guid AlunoId { get; }
        public Guid CursoId { get; }

        public CursoConcluidoEvent(Guid matriculaId, Guid alunoId, Guid cursoId)
        {
            EventId = Guid.NewGuid();
            OcurredAt = DateTime.UtcNow;
            MatriculaId = matriculaId;
            AlunoId = alunoId;
            CursoId = cursoId;
        }
    }
}

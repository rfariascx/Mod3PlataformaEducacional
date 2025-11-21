using System;

namespace BlocosDeConstrucao.DomainEvents
{
    public interface IDomainEvent
    {
        Guid EventId { get; }
        DateTime OcurredAt { get; }
    }
}

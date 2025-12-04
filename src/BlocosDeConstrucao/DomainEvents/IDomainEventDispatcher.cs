using System.Threading.Tasks;

namespace BlocosDeConstrucao.DomainEvents
{
    public interface IDomainEventDispatcher
    {
        Task Dispatch<TEvent>(TEvent domainEvent) where TEvent : IDomainEvent;
    }
}

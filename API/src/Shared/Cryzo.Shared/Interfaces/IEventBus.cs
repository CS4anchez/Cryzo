using Cryzo.Shared.Primitives;

namespace Cryzo.Shared.Interfaces
{
    /// <summary>
    /// Contrato del bus de mensajería para integration events.
    /// La implementación concreta (RabbitMQ, Azure Service Bus, etc.)
    /// vive en Infrastructure — Application y Domain solo conocen esta interfaz.
    /// </summary>
    public interface IEventBus
    {
        /// <summary>
        /// Publica un integration event en el bus.
        /// El evento se envía después de que la transacción de BD confirma (outbox pattern).
        /// </summary>
        Task PublishAsync<TEvent>(TEvent @event, CancellationToken cancellationToken = default)
            where TEvent : IntegrationEvent;
    }
}

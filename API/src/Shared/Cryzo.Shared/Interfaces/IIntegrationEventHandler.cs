using Cryzo.Shared.Primitives;

namespace Cryzo.Shared.Interfaces
{
    /// <summary>
    /// Contrato para los suscriptores de integration events.
    /// Cada microservicio implementa esta interfaz para cada evento que le interesa.
    /// </summary>
    public interface IIntegrationEventHandler<in TEvent>
        where TEvent : IntegrationEvent
    {
        Task HandleAsync(TEvent @event, CancellationToken cancellationToken = default);
    }
}

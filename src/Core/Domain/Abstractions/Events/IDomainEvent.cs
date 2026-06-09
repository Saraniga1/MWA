using MediatR;

namespace Domain.Abstractions.Events;

public interface IDomainEvent : INotification
{
    DateTime OccurredOn { get; }
}

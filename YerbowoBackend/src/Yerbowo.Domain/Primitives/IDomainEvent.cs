namespace Yerbowo.Domain.Primitives;

[JsonDerivedType(typeof(NewsletterInvitedDomainEvent))]
[JsonDerivedType(typeof(NewsletterSubscribedDomainEvent))]
[JsonDerivedType(typeof(UserRegisteredDomainEvent))]
[JsonDerivedType(typeof(OrderPlacedDomainEvent))]
[JsonDerivedType(typeof(OrderCanceledDomainEvent))]
public interface IDomainEvent : INotification 
{ 
}
using E_Ticaret.Domain.Entities;
using MediatR;

namespace E_Ticaret.Domain.Events.Users;
public sealed record UserRegisteredDomainEvent(AppUser AppUser):INotification;

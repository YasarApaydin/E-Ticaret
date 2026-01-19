using E_Ticaret.Domain.Entities;
using E_Ticaret.Domain.Events.Users;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace E_Ticaret.Application.EventHandlers.Users;
internal sealed class UserRegisteredRoleAssignEventHandler(UserManager<AppUser> userManager) : INotificationHandler<UserRegisteredDomainEvent>
{
    public async Task Handle(UserRegisteredDomainEvent notification, CancellationToken cancellationToken)
    {
        var user = notification.AppUser;

     if(!await userManager.IsInRoleAsync(user, "User"))
        {
            await userManager.AddToRoleAsync(user, "User");
        }

    }
}

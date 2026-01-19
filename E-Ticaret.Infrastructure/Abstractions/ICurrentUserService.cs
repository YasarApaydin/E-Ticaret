namespace E_Ticaret.Infrastructure.Abstractions;
public interface ICurrentUserService
{

    Guid UserId { get; }
    bool IsAuthenticated { get; }
    bool IsAdmin { get; }
}

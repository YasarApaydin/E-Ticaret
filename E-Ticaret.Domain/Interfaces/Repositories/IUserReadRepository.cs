using E_Ticaret.Domain.Dtos;
using static E_Ticaret.Domain.Dtos.Pagination;

namespace E_Ticaret.Domain.Interfaces.Repositories
{
    public interface IUserReadRepository
    {
        Task<PagedResult<UserListDto>> GetUsersAsync(UserFilter filter);
    }
}

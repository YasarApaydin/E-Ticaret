using static E_Ticaret.Domain.Dtos.Pagination;

namespace E_Ticaret.Domain.Dtos
{
    public sealed record UserFilter(
        string? Search,
        bool? IsDeleted,
        bool? IsLocked,
        DateTime? CreatedFrom,
        DateTime? CreatedTo,
        PagingParams Paging
    );
}

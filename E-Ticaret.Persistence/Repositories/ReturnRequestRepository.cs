using E_Ticaret.Domain.Entities;
using E_Ticaret.Domain.Interfaces.Repositories;
using E_Ticaret.Persistence.Context;
using GenericRepository;

namespace E_Ticaret.Persistence.Repositories;
internal sealed class ReturnRequestRepository : Repository<ReturnRequest, AppDbContext>, IReturnRequestRepository
{
    public ReturnRequestRepository(AppDbContext context) : base(context)
    {
    }
}

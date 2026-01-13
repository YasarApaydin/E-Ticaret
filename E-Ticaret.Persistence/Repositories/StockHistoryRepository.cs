using E_Ticaret.Domain.Entities;
using E_Ticaret.Domain.Interfaces.Repositories;
using E_Ticaret.Persistence.Context;
using GenericRepository;

namespace E_Ticaret.Persistence.Repositories;
internal sealed class StockHistoryRepository : Repository<StockHistory, AppDbContext>, IStockHistoryRepository
{
    public StockHistoryRepository(AppDbContext context) : base(context)
    {
    }
}

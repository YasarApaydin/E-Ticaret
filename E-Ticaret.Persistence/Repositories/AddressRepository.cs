using E_Ticaret.Domain.Entities;
using E_Ticaret.Domain.Interfaces.Repositories;
using E_Ticaret.Persistence.Context;
using GenericRepository;

namespace E_Ticaret.Persistence.Repositories;
internal sealed class AddressRepository : Repository<UserAddress, AppDbContext>, IAddressRepository
{
    public AddressRepository(AppDbContext context) : base(context)
    {
    }
}

using Application.Services.Repositories;
using Domain.Entities;
using NArchitecture.Core.Persistence.Repositories;
using Persistence.Contexts;

namespace Persistence.Repositories;

public class AccountRepository : EfRepositoryBase<Account, Guid, BaseDbContext>, IAccountRepository
{
    public AccountRepository(BaseDbContext context) : base(context)
    {
    }
}

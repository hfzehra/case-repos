using Domain.Entities;
using NArchitecture.Core.Persistence.Repositories;

namespace Application.Services.Repositories;

public interface IAccountRepository : IAsyncRepository<Account, Guid>, IRepository<Account, Guid>
{
}

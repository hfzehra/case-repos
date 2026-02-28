using Domain.Entities;
using NArchitecture.Core.Persistence.Repositories;

namespace Application.Services.Repositories;

public interface IAccountRepository : IAsyncRepository<Account, int>, IRepository<Account, int>
{
}
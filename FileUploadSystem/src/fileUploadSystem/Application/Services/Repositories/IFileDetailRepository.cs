using Domain.Entities;
using NArchitecture.Core.Persistence.Repositories;

namespace Application.Services.Repositories;

public interface IFileDetailRepository : IAsyncRepository<FileDetail, Guid>, IRepository<FileDetail, Guid>
{
}

using Domain.Entities;
using NArchitecture.Core.Persistence.Repositories;

namespace Application.Services.Repositories;

public interface IFileDetailRepository : IAsyncRepository<FileDetail, int>, IRepository<FileDetail, int>
{
}
using Domain.Entities;
using NArchitecture.Core.Persistence.Repositories;

namespace Application.Services.Repositories;

public interface IFileDetailShareRepository : IAsyncRepository<FileDetailShare, int>, IRepository<FileDetailShare, int>
{
}
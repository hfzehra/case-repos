using Application.Services.Repositories;
using Domain.Entities;
using NArchitecture.Core.Persistence.Repositories;
using Persistence.Contexts;

namespace Persistence.Repositories;

public class FileDetailRepository : EfRepositoryBase<FileDetail, Guid, BaseDbContext>, IFileDetailRepository
{
    public FileDetailRepository(BaseDbContext context) : base(context)
    {
    }
}

using Application.Services.Repositories;
using Domain.Entities;
using NArchitecture.Core.Persistence.Repositories;
using Persistence.Contexts;

namespace Persistence.Repositories;

public class FileDetailShareRepository : EfRepositoryBase<FileDetailShare, int, BaseDbContext>, IFileDetailShareRepository
{
    public FileDetailShareRepository(BaseDbContext context) : base(context)
    {
    }
}
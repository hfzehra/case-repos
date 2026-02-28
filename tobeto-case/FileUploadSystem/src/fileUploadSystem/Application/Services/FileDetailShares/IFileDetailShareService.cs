using NArchitecture.Core.Persistence.Paging;
using Domain.Entities;
using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;

namespace Application.Services.FileDetailShares;

public interface IFileDetailShareService
{
    Task<FileDetailShare?> GetAsync(
        Expression<Func<FileDetailShare, bool>> predicate,
        Func<IQueryable<FileDetailShare>, IIncludableQueryable<FileDetailShare, object>>? include = null,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    );
    Task<IPaginate<FileDetailShare>?> GetListAsync(
        Expression<Func<FileDetailShare, bool>>? predicate = null,
        Func<IQueryable<FileDetailShare>, IOrderedQueryable<FileDetailShare>>? orderBy = null,
        Func<IQueryable<FileDetailShare>, IIncludableQueryable<FileDetailShare, object>>? include = null,
        int index = 0,
        int size = 10,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    );
    Task<FileDetailShare> AddAsync(FileDetailShare fileDetailShare);
    Task<FileDetailShare> UpdateAsync(FileDetailShare fileDetailShare);
    Task<FileDetailShare> DeleteAsync(FileDetailShare fileDetailShare, bool permanent = false);
}

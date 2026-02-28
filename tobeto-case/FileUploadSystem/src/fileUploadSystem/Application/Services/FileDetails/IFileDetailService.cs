using NArchitecture.Core.Persistence.Paging;
using Domain.Entities;
using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;

namespace Application.Services.FileDetails;

public interface IFileDetailService
{
    Task<FileDetail?> GetAsync(
        Expression<Func<FileDetail, bool>> predicate,
        Func<IQueryable<FileDetail>, IIncludableQueryable<FileDetail, object>>? include = null,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    );
    Task<IPaginate<FileDetail>?> GetListAsync(
        Expression<Func<FileDetail, bool>>? predicate = null,
        Func<IQueryable<FileDetail>, IOrderedQueryable<FileDetail>>? orderBy = null,
        Func<IQueryable<FileDetail>, IIncludableQueryable<FileDetail, object>>? include = null,
        int index = 0,
        int size = 10,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    );
    Task<FileDetail> AddAsync(FileDetail fileDetail);
    Task<FileDetail> UpdateAsync(FileDetail fileDetail);
    Task<FileDetail> DeleteAsync(FileDetail fileDetail, bool permanent = false);
}

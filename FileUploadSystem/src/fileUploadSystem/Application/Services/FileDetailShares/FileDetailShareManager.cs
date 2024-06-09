using Application.Features.FileDetailShares.Rules;
using Application.Services.Repositories;
using NArchitecture.Core.Persistence.Paging;
using Domain.Entities;
using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;

namespace Application.Services.FileDetailShares;

public class FileDetailShareManager : IFileDetailShareService
{
    private readonly IFileDetailShareRepository _fileDetailShareRepository;
    private readonly FileDetailShareBusinessRules _fileDetailShareBusinessRules;

    public FileDetailShareManager(IFileDetailShareRepository fileDetailShareRepository, FileDetailShareBusinessRules fileDetailShareBusinessRules)
    {
        _fileDetailShareRepository = fileDetailShareRepository;
        _fileDetailShareBusinessRules = fileDetailShareBusinessRules;
    }

    public async Task<FileDetailShare?> GetAsync(
        Expression<Func<FileDetailShare, bool>> predicate,
        Func<IQueryable<FileDetailShare>, IIncludableQueryable<FileDetailShare, object>>? include = null,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    )
    {
        FileDetailShare? fileDetailShare = await _fileDetailShareRepository.GetAsync(predicate, include, withDeleted, enableTracking, cancellationToken);
        return fileDetailShare;
    }

    public async Task<IPaginate<FileDetailShare>?> GetListAsync(
        Expression<Func<FileDetailShare, bool>>? predicate = null,
        Func<IQueryable<FileDetailShare>, IOrderedQueryable<FileDetailShare>>? orderBy = null,
        Func<IQueryable<FileDetailShare>, IIncludableQueryable<FileDetailShare, object>>? include = null,
        int index = 0,
        int size = 10,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    )
    {
        IPaginate<FileDetailShare> fileDetailShareList = await _fileDetailShareRepository.GetListAsync(
            predicate,
            orderBy,
            include,
            index,
            size,
            withDeleted,
            enableTracking,
            cancellationToken
        );
        return fileDetailShareList;
    }

    public async Task<FileDetailShare> AddAsync(FileDetailShare fileDetailShare)
    {
        FileDetailShare addedFileDetailShare = await _fileDetailShareRepository.AddAsync(fileDetailShare);

        return addedFileDetailShare;
    }

    public async Task<FileDetailShare> UpdateAsync(FileDetailShare fileDetailShare)
    {
        FileDetailShare updatedFileDetailShare = await _fileDetailShareRepository.UpdateAsync(fileDetailShare);

        return updatedFileDetailShare;
    }

    public async Task<FileDetailShare> DeleteAsync(FileDetailShare fileDetailShare, bool permanent = false)
    {
        FileDetailShare deletedFileDetailShare = await _fileDetailShareRepository.DeleteAsync(fileDetailShare);

        return deletedFileDetailShare;
    }
}

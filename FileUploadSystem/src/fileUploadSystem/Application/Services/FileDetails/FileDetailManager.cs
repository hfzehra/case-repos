using Application.Features.FileDetails.Rules;
using Application.Services.Repositories;
using NArchitecture.Core.Persistence.Paging;
using Domain.Entities;
using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;

namespace Application.Services.FileDetails;

public class FileDetailManager : IFileDetailService
{
    private readonly IFileDetailRepository _fileDetailRepository;
    private readonly FileDetailBusinessRules _fileDetailBusinessRules;

    public FileDetailManager(IFileDetailRepository fileDetailRepository, FileDetailBusinessRules fileDetailBusinessRules)
    {
        _fileDetailRepository = fileDetailRepository;
        _fileDetailBusinessRules = fileDetailBusinessRules;
    }

    public async Task<FileDetail?> GetAsync(
        Expression<Func<FileDetail, bool>> predicate,
        Func<IQueryable<FileDetail>, IIncludableQueryable<FileDetail, object>>? include = null,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    )
    {
        FileDetail? fileDetail = await _fileDetailRepository.GetAsync(predicate, include, withDeleted, enableTracking, cancellationToken);
        return fileDetail;
    }

    public async Task<IPaginate<FileDetail>?> GetListAsync(
        Expression<Func<FileDetail, bool>>? predicate = null,
        Func<IQueryable<FileDetail>, IOrderedQueryable<FileDetail>>? orderBy = null,
        Func<IQueryable<FileDetail>, IIncludableQueryable<FileDetail, object>>? include = null,
        int index = 0,
        int size = 10,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    )
    {
        IPaginate<FileDetail> fileDetailList = await _fileDetailRepository.GetListAsync(
            predicate,
            orderBy,
            include,
            index,
            size,
            withDeleted,
            enableTracking,
            cancellationToken
        );
        return fileDetailList;
    }

    public async Task<FileDetail> AddAsync(FileDetail fileDetail)
    {
        FileDetail addedFileDetail = await _fileDetailRepository.AddAsync(fileDetail);

        return addedFileDetail;
    }

    public async Task<FileDetail> UpdateAsync(FileDetail fileDetail)
    {
        FileDetail updatedFileDetail = await _fileDetailRepository.UpdateAsync(fileDetail);

        return updatedFileDetail;
    }

    public async Task<FileDetail> DeleteAsync(FileDetail fileDetail, bool permanent = false)
    {
        FileDetail deletedFileDetail = await _fileDetailRepository.DeleteAsync(fileDetail);

        return deletedFileDetail;
    }
}

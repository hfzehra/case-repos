using Application.Features.FileDetails.Constants;
using Application.Services.Repositories;
using NArchitecture.Core.Application.Rules;
using NArchitecture.Core.CrossCuttingConcerns.Exception.Types;
using NArchitecture.Core.Localization.Abstraction;
using Domain.Entities;

namespace Application.Features.FileDetails.Rules;

public class FileDetailBusinessRules : BaseBusinessRules
{
    private readonly IFileDetailRepository _fileDetailRepository;
    private readonly ILocalizationService _localizationService;

    public FileDetailBusinessRules(IFileDetailRepository fileDetailRepository, ILocalizationService localizationService)
    {
        _fileDetailRepository = fileDetailRepository;
        _localizationService = localizationService;
    }

    private async Task throwBusinessException(string messageKey)
    {
        string message = await _localizationService.GetLocalizedAsync(messageKey, FileDetailsBusinessMessages.SectionName);
        throw new BusinessException(message);
    }

    public async Task FileDetailShouldExistWhenSelected(FileDetail? fileDetail)
    {
        if (fileDetail == null)
            await throwBusinessException(FileDetailsBusinessMessages.FileDetailNotExists);
    }

    public async Task FileDetailIdShouldExistWhenSelected(Guid id, CancellationToken cancellationToken)
    {
        FileDetail? fileDetail = await _fileDetailRepository.GetAsync(
            predicate: fd => fd.Id == id,
            enableTracking: false,
            cancellationToken: cancellationToken
        );
        await FileDetailShouldExistWhenSelected(fileDetail);
    }
}

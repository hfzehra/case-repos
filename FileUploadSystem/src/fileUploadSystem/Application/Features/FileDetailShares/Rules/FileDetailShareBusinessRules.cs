using Application.Features.FileDetailShares.Constants;
using Application.Services.Repositories;
using NArchitecture.Core.Application.Rules;
using NArchitecture.Core.CrossCuttingConcerns.Exception.Types;
using NArchitecture.Core.Localization.Abstraction;
using Domain.Entities;

namespace Application.Features.FileDetailShares.Rules;

public class FileDetailShareBusinessRules : BaseBusinessRules
{
    private readonly IFileDetailShareRepository _fileDetailShareRepository;
    private readonly ILocalizationService _localizationService;

    public FileDetailShareBusinessRules(IFileDetailShareRepository fileDetailShareRepository, ILocalizationService localizationService)
    {
        _fileDetailShareRepository = fileDetailShareRepository;
        _localizationService = localizationService;
    }

    private async Task throwBusinessException(string messageKey)
    {
        string message = await _localizationService.GetLocalizedAsync(messageKey, FileDetailSharesBusinessMessages.SectionName);
        throw new BusinessException(message);
    }

    public async Task FileDetailShareShouldExistWhenSelected(FileDetailShare? fileDetailShare)
    {
        if (fileDetailShare == null)
            await throwBusinessException(FileDetailSharesBusinessMessages.FileDetailShareNotExists);
    }

    public async Task FileDetailShareIdShouldExistWhenSelected(int id, CancellationToken cancellationToken)
    {
        FileDetailShare? fileDetailShare = await _fileDetailShareRepository.GetAsync(
            predicate: fds => fds.Id == id,
            enableTracking: false,
            cancellationToken: cancellationToken
        );
        await FileDetailShareShouldExistWhenSelected(fileDetailShare);
    }
}
using Application.Features.Accounts.Constants;
using Application.Services.Repositories;
using NArchitecture.Core.Application.Rules;
using NArchitecture.Core.CrossCuttingConcerns.Exception.Types;
using NArchitecture.Core.Localization.Abstraction;
using Domain.Entities;

namespace Application.Features.Accounts.Rules;

public class AccountBusinessRules : BaseBusinessRules
{
    private readonly IAccountRepository _accountRepository;
    private readonly ILocalizationService _localizationService;

    public AccountBusinessRules(IAccountRepository accountRepository, ILocalizationService localizationService)
    {
        _accountRepository = accountRepository;
        _localizationService = localizationService;
    }

    private async Task throwBusinessException(string messageKey)
    {
        string message = await _localizationService.GetLocalizedAsync(messageKey, AccountsBusinessMessages.SectionName);
        throw new BusinessException(message);
    }

    public async Task AccountShouldExistWhenSelected(Account? account)
    {
        if (account == null)
            await throwBusinessException(AccountsBusinessMessages.AccountNotExists);
    }

    public async Task AccountIdShouldExistWhenSelected(Guid id, CancellationToken cancellationToken)
    {
        Account? account = await _accountRepository.GetAsync(
            predicate: a => a.Id == id,
            enableTracking: false,
            cancellationToken: cancellationToken
        );
        await AccountShouldExistWhenSelected(account);
    }
}

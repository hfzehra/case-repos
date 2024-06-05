using Application.Features.Accounts.Rules;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using MediatR;

namespace Application.Features.Accounts.Commands.Create;

public class CreateAccountCommand : IRequest<CreatedAccountResponse>
{
    public int UserId { get; set; }
    public string Name { get; set; }

    public class CreateAccountCommandHandler : IRequestHandler<CreateAccountCommand, CreatedAccountResponse>
    {
        private readonly IMapper _mapper;
        private readonly IAccountRepository _accountRepository;
        private readonly AccountBusinessRules _accountBusinessRules;

        public CreateAccountCommandHandler(IMapper mapper, IAccountRepository accountRepository,
                                         AccountBusinessRules accountBusinessRules)
        {
            _mapper = mapper;
            _accountRepository = accountRepository;
            _accountBusinessRules = accountBusinessRules;
        }

        public async Task<CreatedAccountResponse> Handle(CreateAccountCommand request, CancellationToken cancellationToken)
        {
            Account account = _mapper.Map<Account>(request);

            await _accountRepository.AddAsync(account);

            CreatedAccountResponse response = _mapper.Map<CreatedAccountResponse>(account);
            return response;
        }
    }
}

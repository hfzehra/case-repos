using Application.Features.Accounts.Rules;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Accounts.Queries.GetAllFileByUserId;
public class GetAllFileByUserIdQuery : IRequest<GetAllFileByUserIdResponse>
{
    public Guid Id { get; set; }

    public class GetAllFileByUserIdQueryHandler : IRequestHandler<GetAllFileByUserIdQuery, GetAllFileByUserIdResponse>
    {
        private readonly IMapper _mapper;
        private readonly IAccountRepository _accountRepository;
        private readonly AccountBusinessRules _accountBusinessRules;

        public GetAllFileByUserIdQueryHandler(IMapper mapper, IAccountRepository accountRepository, AccountBusinessRules accountBusinessRules)
        {
            _mapper = mapper;
            _accountRepository = accountRepository;
            _accountBusinessRules = accountBusinessRules;
        }

        public async Task<GetAllFileByUserIdResponse> Handle(GetAllFileByUserIdQuery request, CancellationToken cancellationToken)
        {
            Account account = await _accountRepository.GetAsync(
                    predicate: ps => ps.Id == request.Id,
                    include: ps => ps.Include(x => x.FileDetailShares).ThenInclude(x => x.FileDetail),
                    cancellationToken: cancellationToken
                    );

            GetAllFileByUserIdResponse response = _mapper.Map<GetAllFileByUserIdResponse>(account);
            return response;
        }
    }
}

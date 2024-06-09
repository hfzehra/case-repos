using Application.Features.FileDetailShares.Rules;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using MediatR;

namespace Application.Features.FileDetailShares.Queries.GetById;

public class GetByIdFileDetailShareQuery : IRequest<GetByIdFileDetailShareResponse>
{
    public int Id { get; set; }

    public class GetByIdFileDetailShareQueryHandler : IRequestHandler<GetByIdFileDetailShareQuery, GetByIdFileDetailShareResponse>
    {
        private readonly IMapper _mapper;
        private readonly IFileDetailShareRepository _fileDetailShareRepository;
        private readonly FileDetailShareBusinessRules _fileDetailShareBusinessRules;

        public GetByIdFileDetailShareQueryHandler(IMapper mapper, IFileDetailShareRepository fileDetailShareRepository, FileDetailShareBusinessRules fileDetailShareBusinessRules)
        {
            _mapper = mapper;
            _fileDetailShareRepository = fileDetailShareRepository;
            _fileDetailShareBusinessRules = fileDetailShareBusinessRules;
        }

        public async Task<GetByIdFileDetailShareResponse> Handle(GetByIdFileDetailShareQuery request, CancellationToken cancellationToken)
        {
            FileDetailShare? fileDetailShare = await _fileDetailShareRepository.GetAsync(predicate: fds => fds.Id == request.Id, cancellationToken: cancellationToken);
            await _fileDetailShareBusinessRules.FileDetailShareShouldExistWhenSelected(fileDetailShare);

            GetByIdFileDetailShareResponse response = _mapper.Map<GetByIdFileDetailShareResponse>(fileDetailShare);
            return response;
        }
    }
}
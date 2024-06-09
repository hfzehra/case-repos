using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using NArchitecture.Core.Application.Requests;
using NArchitecture.Core.Application.Responses;
using NArchitecture.Core.Persistence.Paging;
using MediatR;

namespace Application.Features.FileDetailShares.Queries.GetList;

public class GetListFileDetailShareQuery : IRequest<GetListResponse<GetListFileDetailShareListItemDto>>
{
    public PageRequest PageRequest { get; set; }

    public class GetListFileDetailShareQueryHandler : IRequestHandler<GetListFileDetailShareQuery, GetListResponse<GetListFileDetailShareListItemDto>>
    {
        private readonly IFileDetailShareRepository _fileDetailShareRepository;
        private readonly IMapper _mapper;

        public GetListFileDetailShareQueryHandler(IFileDetailShareRepository fileDetailShareRepository, IMapper mapper)
        {
            _fileDetailShareRepository = fileDetailShareRepository;
            _mapper = mapper;
        }

        public async Task<GetListResponse<GetListFileDetailShareListItemDto>> Handle(GetListFileDetailShareQuery request, CancellationToken cancellationToken)
        {
            IPaginate<FileDetailShare> fileDetailShares = await _fileDetailShareRepository.GetListAsync(
                index: request.PageRequest.PageIndex,
                size: request.PageRequest.PageSize, 
                cancellationToken: cancellationToken
            );

            GetListResponse<GetListFileDetailShareListItemDto> response = _mapper.Map<GetListResponse<GetListFileDetailShareListItemDto>>(fileDetailShares);
            return response;
        }
    }
}
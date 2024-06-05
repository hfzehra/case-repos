using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using NArchitecture.Core.Application.Requests;
using NArchitecture.Core.Application.Responses;
using NArchitecture.Core.Persistence.Paging;
using MediatR;

namespace Application.Features.FileDetails.Queries.GetList;

public class GetListFileDetailQuery : IRequest<GetListResponse<GetListFileDetailListItemDto>>
{
    public PageRequest PageRequest { get; set; }

    public class GetListFileDetailQueryHandler : IRequestHandler<GetListFileDetailQuery, GetListResponse<GetListFileDetailListItemDto>>
    {
        private readonly IFileDetailRepository _fileDetailRepository;
        private readonly IMapper _mapper;

        public GetListFileDetailQueryHandler(IFileDetailRepository fileDetailRepository, IMapper mapper)
        {
            _fileDetailRepository = fileDetailRepository;
            _mapper = mapper;
        }

        public async Task<GetListResponse<GetListFileDetailListItemDto>> Handle(GetListFileDetailQuery request, CancellationToken cancellationToken)
        {
            IPaginate<FileDetail> fileDetails = await _fileDetailRepository.GetListAsync(
                index: request.PageRequest.PageIndex,
                size: request.PageRequest.PageSize, 
                cancellationToken: cancellationToken
            );

            GetListResponse<GetListFileDetailListItemDto> response = _mapper.Map<GetListResponse<GetListFileDetailListItemDto>>(fileDetails);
            return response;
        }
    }
}

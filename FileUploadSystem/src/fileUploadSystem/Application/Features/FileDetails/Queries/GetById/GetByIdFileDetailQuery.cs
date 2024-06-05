using Application.Features.FileDetails.Rules;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using MediatR;

namespace Application.Features.FileDetails.Queries.GetById;

public class GetByIdFileDetailQuery : IRequest<GetByIdFileDetailResponse>
{
    public Guid Id { get; set; }

    public class GetByIdFileDetailQueryHandler : IRequestHandler<GetByIdFileDetailQuery, GetByIdFileDetailResponse>
    {
        private readonly IMapper _mapper;
        private readonly IFileDetailRepository _fileDetailRepository;
        private readonly FileDetailBusinessRules _fileDetailBusinessRules;

        public GetByIdFileDetailQueryHandler(IMapper mapper, IFileDetailRepository fileDetailRepository, FileDetailBusinessRules fileDetailBusinessRules)
        {
            _mapper = mapper;
            _fileDetailRepository = fileDetailRepository;
            _fileDetailBusinessRules = fileDetailBusinessRules;
        }

        public async Task<GetByIdFileDetailResponse> Handle(GetByIdFileDetailQuery request, CancellationToken cancellationToken)
        {
            FileDetail? fileDetail = await _fileDetailRepository.GetAsync(predicate: fd => fd.Id == request.Id, cancellationToken: cancellationToken);
            await _fileDetailBusinessRules.FileDetailShouldExistWhenSelected(fileDetail);

            GetByIdFileDetailResponse response = _mapper.Map<GetByIdFileDetailResponse>(fileDetail);
            return response;
        }
    }
}

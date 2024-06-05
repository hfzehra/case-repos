using Application.Features.FileDetails.Rules;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using MediatR;

namespace Application.Features.FileDetails.Commands.Create;

public class CreateFileDetailCommand : IRequest<CreatedFileDetailResponse>
{
    public string FileName { get; set; }
    public string FileURL { get; set; }

    public class CreateFileDetailCommandHandler : IRequestHandler<CreateFileDetailCommand, CreatedFileDetailResponse>
    {
        private readonly IMapper _mapper;
        private readonly IFileDetailRepository _fileDetailRepository;
        private readonly FileDetailBusinessRules _fileDetailBusinessRules;

        public CreateFileDetailCommandHandler(IMapper mapper, IFileDetailRepository fileDetailRepository,
                                         FileDetailBusinessRules fileDetailBusinessRules)
        {
            _mapper = mapper;
            _fileDetailRepository = fileDetailRepository;
            _fileDetailBusinessRules = fileDetailBusinessRules;
        }

        public async Task<CreatedFileDetailResponse> Handle(CreateFileDetailCommand request, CancellationToken cancellationToken)
        {
            FileDetail fileDetail = _mapper.Map<FileDetail>(request);

            await _fileDetailRepository.AddAsync(fileDetail);

            CreatedFileDetailResponse response = _mapper.Map<CreatedFileDetailResponse>(fileDetail);
            return response;
        }
    }
}

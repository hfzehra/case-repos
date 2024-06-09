using Application.Features.FileDetailShares.Rules;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using MediatR;

namespace Application.Features.FileDetailShares.Commands.Create;

public class CreateFileDetailShareCommand : IRequest<CreatedFileDetailShareResponse>
{
    public int FileDetailId { get; set; }
    public int AccountId { get; set; }

    public class CreateFileDetailShareCommandHandler : IRequestHandler<CreateFileDetailShareCommand, CreatedFileDetailShareResponse>
    {
        private readonly IMapper _mapper;
        private readonly IFileDetailShareRepository _fileDetailShareRepository;
        private readonly FileDetailShareBusinessRules _fileDetailShareBusinessRules;

        public CreateFileDetailShareCommandHandler(IMapper mapper, IFileDetailShareRepository fileDetailShareRepository,
                                         FileDetailShareBusinessRules fileDetailShareBusinessRules)
        {
            _mapper = mapper;
            _fileDetailShareRepository = fileDetailShareRepository;
            _fileDetailShareBusinessRules = fileDetailShareBusinessRules;
        }

        public async Task<CreatedFileDetailShareResponse> Handle(CreateFileDetailShareCommand request, CancellationToken cancellationToken)
        {
            FileDetailShare fileDetailShare = _mapper.Map<FileDetailShare>(request);

            await _fileDetailShareRepository.AddAsync(fileDetailShare);

            CreatedFileDetailShareResponse response = _mapper.Map<CreatedFileDetailShareResponse>(fileDetailShare);
            return response;
        }
    }
}
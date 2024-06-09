using Application.Features.FileDetailShares.Constants;
using Application.Features.FileDetailShares.Rules;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using MediatR;

namespace Application.Features.FileDetailShares.Commands.Delete;

public class DeleteFileDetailShareCommand : IRequest<DeletedFileDetailShareResponse>
{
    public int Id { get; set; }

    public class DeleteFileDetailShareCommandHandler : IRequestHandler<DeleteFileDetailShareCommand, DeletedFileDetailShareResponse>
    {
        private readonly IMapper _mapper;
        private readonly IFileDetailShareRepository _fileDetailShareRepository;
        private readonly FileDetailShareBusinessRules _fileDetailShareBusinessRules;

        public DeleteFileDetailShareCommandHandler(IMapper mapper, IFileDetailShareRepository fileDetailShareRepository,
                                         FileDetailShareBusinessRules fileDetailShareBusinessRules)
        {
            _mapper = mapper;
            _fileDetailShareRepository = fileDetailShareRepository;
            _fileDetailShareBusinessRules = fileDetailShareBusinessRules;
        }

        public async Task<DeletedFileDetailShareResponse> Handle(DeleteFileDetailShareCommand request, CancellationToken cancellationToken)
        {
            FileDetailShare? fileDetailShare = await _fileDetailShareRepository.GetAsync(predicate: fds => fds.Id == request.Id, cancellationToken: cancellationToken);
            await _fileDetailShareBusinessRules.FileDetailShareShouldExistWhenSelected(fileDetailShare);

            await _fileDetailShareRepository.DeleteAsync(fileDetailShare!);

            DeletedFileDetailShareResponse response = _mapper.Map<DeletedFileDetailShareResponse>(fileDetailShare);
            return response;
        }
    }
}
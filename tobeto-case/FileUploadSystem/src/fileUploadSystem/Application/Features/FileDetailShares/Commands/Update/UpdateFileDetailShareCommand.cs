using Application.Features.FileDetailShares.Rules;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using MediatR;

namespace Application.Features.FileDetailShares.Commands.Update;

public class UpdateFileDetailShareCommand : IRequest<UpdatedFileDetailShareResponse>
{
    public int Id { get; set; }
    public int FileDetailId { get; set; }
    public int AccountId { get; set; }

    public class UpdateFileDetailShareCommandHandler : IRequestHandler<UpdateFileDetailShareCommand, UpdatedFileDetailShareResponse>
    {
        private readonly IMapper _mapper;
        private readonly IFileDetailShareRepository _fileDetailShareRepository;
        private readonly FileDetailShareBusinessRules _fileDetailShareBusinessRules;

        public UpdateFileDetailShareCommandHandler(IMapper mapper, IFileDetailShareRepository fileDetailShareRepository,
                                         FileDetailShareBusinessRules fileDetailShareBusinessRules)
        {
            _mapper = mapper;
            _fileDetailShareRepository = fileDetailShareRepository;
            _fileDetailShareBusinessRules = fileDetailShareBusinessRules;
        }

        public async Task<UpdatedFileDetailShareResponse> Handle(UpdateFileDetailShareCommand request, CancellationToken cancellationToken)
        {
            FileDetailShare? fileDetailShare = await _fileDetailShareRepository.GetAsync(predicate: fds => fds.Id == request.Id, cancellationToken: cancellationToken);
            await _fileDetailShareBusinessRules.FileDetailShareShouldExistWhenSelected(fileDetailShare);
            fileDetailShare = _mapper.Map(request, fileDetailShare);

            await _fileDetailShareRepository.UpdateAsync(fileDetailShare!);

            UpdatedFileDetailShareResponse response = _mapper.Map<UpdatedFileDetailShareResponse>(fileDetailShare);
            return response;
        }
    }
}
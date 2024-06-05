using Application.Features.FileDetails.Constants;
using Application.Features.FileDetails.Rules;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using MediatR;

namespace Application.Features.FileDetails.Commands.Delete;

public class DeleteFileDetailCommand : IRequest<DeletedFileDetailResponse>
{
    public Guid Id { get; set; }

    public class DeleteFileDetailCommandHandler : IRequestHandler<DeleteFileDetailCommand, DeletedFileDetailResponse>
    {
        private readonly IMapper _mapper;
        private readonly IFileDetailRepository _fileDetailRepository;
        private readonly FileDetailBusinessRules _fileDetailBusinessRules;

        public DeleteFileDetailCommandHandler(IMapper mapper, IFileDetailRepository fileDetailRepository,
                                         FileDetailBusinessRules fileDetailBusinessRules)
        {
            _mapper = mapper;
            _fileDetailRepository = fileDetailRepository;
            _fileDetailBusinessRules = fileDetailBusinessRules;
        }

        public async Task<DeletedFileDetailResponse> Handle(DeleteFileDetailCommand request, CancellationToken cancellationToken)
        {
            FileDetail? fileDetail = await _fileDetailRepository.GetAsync(predicate: fd => fd.Id == request.Id, cancellationToken: cancellationToken);
            await _fileDetailBusinessRules.FileDetailShouldExistWhenSelected(fileDetail);

            await _fileDetailRepository.DeleteAsync(fileDetail!);

            DeletedFileDetailResponse response = _mapper.Map<DeletedFileDetailResponse>(fileDetail);
            return response;
        }
    }
}

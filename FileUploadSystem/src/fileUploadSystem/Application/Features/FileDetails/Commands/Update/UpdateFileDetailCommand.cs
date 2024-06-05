using Application.Features.FileDetails.Rules;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using MediatR;

namespace Application.Features.FileDetails.Commands.Update;

public class UpdateFileDetailCommand : IRequest<UpdatedFileDetailResponse>
{
    public Guid Id { get; set; }
    public string FileName { get; set; }
    public string FileURL { get; set; }

    public class UpdateFileDetailCommandHandler : IRequestHandler<UpdateFileDetailCommand, UpdatedFileDetailResponse>
    {
        private readonly IMapper _mapper;
        private readonly IFileDetailRepository _fileDetailRepository;
        private readonly FileDetailBusinessRules _fileDetailBusinessRules;

        public UpdateFileDetailCommandHandler(IMapper mapper, IFileDetailRepository fileDetailRepository,
                                         FileDetailBusinessRules fileDetailBusinessRules)
        {
            _mapper = mapper;
            _fileDetailRepository = fileDetailRepository;
            _fileDetailBusinessRules = fileDetailBusinessRules;
        }

        public async Task<UpdatedFileDetailResponse> Handle(UpdateFileDetailCommand request, CancellationToken cancellationToken)
        {
            FileDetail? fileDetail = await _fileDetailRepository.GetAsync(predicate: fd => fd.Id == request.Id, cancellationToken: cancellationToken);
            await _fileDetailBusinessRules.FileDetailShouldExistWhenSelected(fileDetail);
            fileDetail = _mapper.Map(request, fileDetail);

            await _fileDetailRepository.UpdateAsync(fileDetail!);

            UpdatedFileDetailResponse response = _mapper.Map<UpdatedFileDetailResponse>(fileDetail);
            return response;
        }
    }
}

using NArchitecture.Core.Application.Responses;

namespace Application.Features.FileDetails.Commands.Delete;

public class DeletedFileDetailResponse : IResponse
{
    public Guid Id { get; set; }
}

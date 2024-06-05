using NArchitecture.Core.Application.Responses;

namespace Application.Features.FileDetails.Commands.Update;

public class UpdatedFileDetailResponse : IResponse
{
    public Guid Id { get; set; }
    public string FileName { get; set; }
    public string FileURL { get; set; }
}

using NArchitecture.Core.Application.Responses;

namespace Application.Features.FileDetails.Queries.GetById;

public class GetByIdFileDetailResponse : IResponse
{
    public Guid Id { get; set; }
    public string FileName { get; set; }
    public string FileURL { get; set; }
}

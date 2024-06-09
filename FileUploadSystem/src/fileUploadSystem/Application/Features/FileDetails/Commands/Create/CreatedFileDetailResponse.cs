using NArchitecture.Core.Application.Responses;

namespace Application.Features.FileDetails.Commands.Create;

public class CreatedFileDetailResponse : IResponse
{
    public int Id { get; set; }
    public string FileName { get; set; }
    public string FileURL { get; set; }
}
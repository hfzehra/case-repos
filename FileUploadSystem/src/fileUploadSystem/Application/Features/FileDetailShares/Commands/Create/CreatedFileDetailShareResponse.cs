using NArchitecture.Core.Application.Responses;

namespace Application.Features.FileDetailShares.Commands.Create;

public class CreatedFileDetailShareResponse : IResponse
{
    public int Id { get; set; }
    public int FileDetailId { get; set; }
    public int AccountId { get; set; }
}
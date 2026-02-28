using NArchitecture.Core.Application.Responses;

namespace Application.Features.FileDetailShares.Commands.Update;

public class UpdatedFileDetailShareResponse : IResponse
{
    public int Id { get; set; }
    public int FileDetailId { get; set; }
    public int AccountId { get; set; }
}
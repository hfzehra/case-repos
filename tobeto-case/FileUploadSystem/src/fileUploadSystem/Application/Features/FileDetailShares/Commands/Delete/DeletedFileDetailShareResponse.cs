using NArchitecture.Core.Application.Responses;

namespace Application.Features.FileDetailShares.Commands.Delete;

public class DeletedFileDetailShareResponse : IResponse
{
    public int Id { get; set; }
}
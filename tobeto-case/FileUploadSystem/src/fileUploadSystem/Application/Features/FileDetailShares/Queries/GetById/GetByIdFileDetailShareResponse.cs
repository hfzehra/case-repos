using NArchitecture.Core.Application.Responses;

namespace Application.Features.FileDetailShares.Queries.GetById;

public class GetByIdFileDetailShareResponse : IResponse
{
    public int Id { get; set; }
    public int FileDetailId { get; set; }
    public int AccountId { get; set; }
}
using NArchitecture.Core.Application.Dtos;

namespace Application.Features.FileDetailShares.Queries.GetList;

public class GetListFileDetailShareListItemDto : IDto
{
    public int Id { get; set; }
    public int FileDetailId { get; set; }
    public int AccountId { get; set; }
}
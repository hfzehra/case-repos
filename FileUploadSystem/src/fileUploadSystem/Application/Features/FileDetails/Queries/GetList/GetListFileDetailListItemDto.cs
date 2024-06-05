using NArchitecture.Core.Application.Dtos;

namespace Application.Features.FileDetails.Queries.GetList;

public class GetListFileDetailListItemDto : IDto
{
    public Guid Id { get; set; }
    public string FileName { get; set; }
    public string FileURL { get; set; }
}

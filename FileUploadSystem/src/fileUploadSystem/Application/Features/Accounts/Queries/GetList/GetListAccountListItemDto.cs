using NArchitecture.Core.Application.Dtos;

namespace Application.Features.Accounts.Queries.GetList;

public class GetListAccountListItemDto : IDto
{
    public Guid Id { get; set; }
    public int UserId { get; set; }
    public string Name { get; set; }
}
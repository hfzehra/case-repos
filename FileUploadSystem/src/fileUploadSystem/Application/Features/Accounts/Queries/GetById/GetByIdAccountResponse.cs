using NArchitecture.Core.Application.Responses;

namespace Application.Features.Accounts.Queries.GetById;

public class GetByIdAccountResponse : IResponse
{
    public Guid Id { get; set; }
    public int UserId { get; set; }
    public string Name { get; set; }
}

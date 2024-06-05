using NArchitecture.Core.Application.Responses;

namespace Application.Features.Accounts.Commands.Update;

public class UpdatedAccountResponse : IResponse
{
    public Guid Id { get; set; }
    public int UserId { get; set; }
    public string Name { get; set; }
}

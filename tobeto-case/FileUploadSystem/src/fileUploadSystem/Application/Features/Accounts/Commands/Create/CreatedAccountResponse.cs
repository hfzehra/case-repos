using NArchitecture.Core.Application.Responses;

namespace Application.Features.Accounts.Commands.Create;

public class CreatedAccountResponse : IResponse
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Name { get; set; }
}
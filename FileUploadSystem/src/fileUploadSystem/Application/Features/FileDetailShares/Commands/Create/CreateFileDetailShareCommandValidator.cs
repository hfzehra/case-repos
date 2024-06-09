using FluentValidation;

namespace Application.Features.FileDetailShares.Commands.Create;

public class CreateFileDetailShareCommandValidator : AbstractValidator<CreateFileDetailShareCommand>
{
    public CreateFileDetailShareCommandValidator()
    {
        RuleFor(c => c.FileDetailId).NotEmpty();
        RuleFor(c => c.AccountId).NotEmpty();
    }
}
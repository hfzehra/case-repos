using FluentValidation;

namespace Application.Features.FileDetailShares.Commands.Update;

public class UpdateFileDetailShareCommandValidator : AbstractValidator<UpdateFileDetailShareCommand>
{
    public UpdateFileDetailShareCommandValidator()
    {
        RuleFor(c => c.Id).NotEmpty();
        RuleFor(c => c.FileDetailId).NotEmpty();
        RuleFor(c => c.AccountId).NotEmpty();
    }
}
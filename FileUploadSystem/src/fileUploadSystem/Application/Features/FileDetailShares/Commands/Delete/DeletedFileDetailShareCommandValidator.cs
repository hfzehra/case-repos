using FluentValidation;

namespace Application.Features.FileDetailShares.Commands.Delete;

public class DeleteFileDetailShareCommandValidator : AbstractValidator<DeleteFileDetailShareCommand>
{
    public DeleteFileDetailShareCommandValidator()
    {
        RuleFor(c => c.Id).NotEmpty();
    }
}
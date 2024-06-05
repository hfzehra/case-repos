using FluentValidation;

namespace Application.Features.FileDetails.Commands.Delete;

public class DeleteFileDetailCommandValidator : AbstractValidator<DeleteFileDetailCommand>
{
    public DeleteFileDetailCommandValidator()
    {
        RuleFor(c => c.Id).NotEmpty();
    }
}

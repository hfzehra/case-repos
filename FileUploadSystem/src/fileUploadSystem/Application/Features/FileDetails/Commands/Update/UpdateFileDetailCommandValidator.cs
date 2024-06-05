using FluentValidation;

namespace Application.Features.FileDetails.Commands.Update;

public class UpdateFileDetailCommandValidator : AbstractValidator<UpdateFileDetailCommand>
{
    public UpdateFileDetailCommandValidator()
    {
        RuleFor(c => c.Id).NotEmpty();
        RuleFor(c => c.FileName).NotEmpty();
        RuleFor(c => c.FileURL).NotEmpty();
    }
}

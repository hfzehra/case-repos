using FluentValidation;

namespace Application.Features.FileDetails.Commands.Create;

public class CreateFileDetailCommandValidator : AbstractValidator<CreateFileDetailCommand>
{
    public CreateFileDetailCommandValidator()
    {
        RuleFor(c => c.FileName).NotEmpty();
        RuleFor(c => c.FileURL).NotEmpty();
    }
}

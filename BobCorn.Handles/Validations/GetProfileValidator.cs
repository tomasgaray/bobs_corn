using BobCorn.Handles.Commands;
using FluentValidation;

namespace BobCorn.Handles.Validations;

public class GetProfileValidator : AbstractValidator<GetProfileCommand>
{
    public GetProfileValidator()
    {
        RuleFor(x => x.Email).NotEmpty().WithMessage("Email address is required.").EmailAddress().WithMessage("A valid email address is required.");
    }
}
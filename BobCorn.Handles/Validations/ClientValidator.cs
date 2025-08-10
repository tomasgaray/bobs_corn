using BobCorn.Domain.Entities;
using FluentValidation;

namespace BobCorn.Handles.Validations;

public class ClientValidator : AbstractValidator<Client>
{
    public ClientValidator()
    {
        RuleFor(x => x.Email).NotEmpty().WithMessage("Email address is required.").EmailAddress().WithMessage("A valid email address is required.");
    }
}
using BobCorn.Handles.Commands;
using FluentValidation;

namespace BobCorn.Handles.Validations;

public class BuyCornValidator : AbstractValidator<BuyCornCommand>
{
    public BuyCornValidator()
    {
        RuleFor(x => x.Email).NotEmpty().WithMessage("Email address is required.").EmailAddress().WithMessage("A valid email address is required.");
        RuleFor(x => x.ItemId).NotEmpty().WithMessage("ItemId is required.");
    }
}
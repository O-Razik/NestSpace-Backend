using FluentValidation;
using UserSpaceService.ABS.Dtos;
using UserSpaceService.BLL.Localization;

namespace UserSpaceService.BLL.Validators;

public class LoginDtoShortValidator : AbstractValidator<LoginDto>
{
    public LoginDtoShortValidator(ITranslator t)
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage(t.Get("validation.emailRequired"))
            .EmailAddress().WithMessage(t.Get("validation.emailInvalid"))
            .MaximumLength(MaxEmailLength);

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage(t.Get("validation.passwordRequired"));
    }

    private const int MaxEmailLength = 256;
}

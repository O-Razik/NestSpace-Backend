using FluentValidation;
using UserSpaceService.ABS.Dtos;
using UserSpaceService.BLL.Localization;

namespace UserSpaceService.BLL.Validators;

public class RegisterDtoShortValidator : AbstractValidator<RegisterDto>
{
    public RegisterDtoShortValidator(ITranslator t)
    {
        RuleFor(x => x.Username)
            .NotEmpty().WithMessage(t.Get("validation.usernameRequired"))
            .MaximumLength(MaxNameLength).WithMessage(t.Get("validation.usernameInvalid"));

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage(t.Get("validation.emailRequired"))
            .EmailAddress().WithMessage(t.Get("validation.emailInvalid"))
            .MaximumLength(MaxEmailLength).WithMessage(t.Get("validation.emailInvalid"));

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage(t.Get("validation.passwordRequired"))
            .Must(HasUpperCase).WithMessage(t.Get("validation.passwordUppercase"))
            .Must(HasLowerCase).WithMessage(t.Get("validation.passwordLowercase"))
            .Must(HasDigit).WithMessage(t.Get("validation.passwordDigit"))
            .Must(HasSpecialChar).WithMessage(t.Get("validation.passwordSpecial"))
            .MinimumLength(MinPasswordLength).WithMessage(t.Get("validation.passwordTooShort"))
            .NotEqual(x => x.Username).WithMessage(t.Get("validation.passwordSameAsUsername"))
            .MaximumLength(MaxPasswordLength);
    }

    private static bool HasUpperCase(string password) => password.Any(char.IsUpper);
    private static bool HasLowerCase(string password) => password.Any(char.IsLower);
    private static bool HasDigit(string password) => password.Any(char.IsDigit);
    private static bool HasSpecialChar(string password) => password.Any(ch => !char.IsLetterOrDigit(ch));

    private const int MaxNameLength = 100;
    private const int MaxEmailLength = 255;
    private const int MaxPasswordLength = 255;
    private const int MinPasswordLength = 8;
}

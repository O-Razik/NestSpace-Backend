using FluentValidation;
using UserSpaceService.ABS.Dtos;
using UserSpaceService.BLL.Localization;

namespace UserSpaceService.BLL.Validators;

public class ChangePasswordDtoValidator : AbstractValidator<ChangePasswordDto>
{
    public ChangePasswordDtoValidator(ITranslator t)
    {
        RuleFor(x => x.CurrentPassword)
            .NotEmpty().WithMessage(t.Get("validation.currentPasswordRequired"));

        RuleFor(x => x.NewPassword)
            .NotEmpty().WithMessage(t.Get("validation.newPasswordRequired"))
            .Must(HasUpperCase).WithMessage(t.Get("validation.passwordUppercase"))
            .Must(HasLowerCase).WithMessage(t.Get("validation.passwordLowercase"))
            .Must(HasDigit).WithMessage(t.Get("validation.passwordDigit"))
            .Must(HasSpecialChar).WithMessage(t.Get("validation.passwordSpecial"))
            .MinimumLength(MinPasswordLength).WithMessage(t.Get("validation.passwordTooShort"))
            .MaximumLength(MaxPasswordLength);
    }

    private static bool HasUpperCase(string password) => password.Any(char.IsUpper);
    private static bool HasLowerCase(string password) => password.Any(char.IsLower);
    private static bool HasDigit(string password) => password.Any(char.IsDigit);
    private static bool HasSpecialChar(string password) => password.Any(ch => !char.IsLetterOrDigit(ch));

    private const int MinPasswordLength = 8;
    private const int MaxPasswordLength = 255;
}

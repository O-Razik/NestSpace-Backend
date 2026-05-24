using FluentValidation;
using UserSpaceService.ABS.Dtos;
using UserSpaceService.BLL.Localization;

namespace UserSpaceService.BLL.Validators;

public class SpaceRoleDtoShortValidator : AbstractValidator<SpaceRoleDtoShort>
{
    public SpaceRoleDtoShortValidator(ITranslator t)
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage(t.Get("validation.nameRequired"))
            .MaximumLength(MaxStringLength).WithMessage(t.Get("validation.nameInvalid"))
            .MinimumLength(MinStringLength).WithMessage(t.Get("validation.nameTooShort"));

        RuleFor(x => x.RolePermissions)
            .NotEmpty().WithMessage(t.Get("validation.rolePermissionsRequired"));
    }

    private const int MaxStringLength = 255;
    private const int MinStringLength = 3;
}

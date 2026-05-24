using FluentValidation;
using UserSpaceService.ABS.Dtos;
using UserSpaceService.BLL.Localization;

namespace UserSpaceService.BLL.Validators;

public class AddSpaceMemberDtoValidator : AbstractValidator<AddSpaceMemberDto>
{
    public AddSpaceMemberDtoValidator(ITranslator t)
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage(t.Get("validation.userIdRequired"));

        RuleFor(x => x.RoleId)
            .NotEmpty().WithMessage(t.Get("validation.roleIdRequired"));
    }
}

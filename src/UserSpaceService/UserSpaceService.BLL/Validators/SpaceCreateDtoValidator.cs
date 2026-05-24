using FluentValidation;
using UserSpaceService.ABS.Dtos;
using UserSpaceService.BLL.Localization;

namespace UserSpaceService.BLL.Validators;

public class SpaceCreateDtoValidator : AbstractValidator<CreateSpaceDto>
{
    public SpaceCreateDtoValidator(ITranslator t)
    {
        RuleFor(x => x.CreatorId)
            .NotEmpty().WithMessage(t.Get("validation.creatorIdRequired"));

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage(t.Get("validation.nameRequired"))
            .MaximumLength(MaxNameLength).WithMessage(t.Get("validation.nameInvalid"))
            .MinimumLength(MinNameLength).WithMessage(t.Get("validation.nameTooShort"));
    }

    private const int MaxNameLength = 200;
    private const int MinNameLength = 3;
}

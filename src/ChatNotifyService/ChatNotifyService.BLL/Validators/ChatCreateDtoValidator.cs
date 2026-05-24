using ChatNotifyService.ABS.Dtos;
using FluentValidation;

namespace ChatNotifyService.BLL.Validators;

public class ChatCreateDtoValidator : AbstractValidator<ChatCreateDto>
{
    public ChatCreateDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required.")
            .MaximumLength(MaxNameLength).WithMessage("Name is invalid.")
            .MinimumLength(MinNameLength).WithMessage("Name is too short.");

        RuleForEach(x => x.Members).ChildRules(member =>
        {
            member.RuleFor(m => m.MemberId)
                .NotEmpty().WithMessage("MemberId cannot be empty.");
        });
    }
    
    private const int MaxNameLength = 200;
    private const int MinNameLength = 3;
}

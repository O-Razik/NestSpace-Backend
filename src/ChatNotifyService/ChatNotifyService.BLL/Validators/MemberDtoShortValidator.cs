using ChatNotifyService.ABS.Dtos;
using ChatNotifyService.ABS.Models;
using FluentValidation;

namespace ChatNotifyService.BLL.Validators;

public class MemberDtoShortValidator : AbstractValidator<MemberDtoShort>
{
    public MemberDtoShortValidator()
    {
        RuleFor(x => x.ChatId)
            .NotEmpty().WithMessage("ChatId is required.");

        RuleFor(x => x.MemberId)
            .NotEmpty().WithMessage("MemberId is required.");

        RuleFor(x => x.PermissionLevel)
            .IsInEnum().WithMessage("PermissionLevel is invalid.");
    }
}

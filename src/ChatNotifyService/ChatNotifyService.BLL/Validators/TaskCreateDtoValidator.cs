using ChatNotifyService.ABS.Dtos;
using FluentValidation;

namespace ChatNotifyService.BLL.Validators;

public class TaskCreateDtoValidator : AbstractValidator<TaskCreateDto>
{
    public TaskCreateDtoValidator()
    {
        RuleFor(x => x.SpaceId)
            .NotEmpty().WithMessage("SpaceId is required.");

        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required.")
            .MaximumLength(MaxTitleLength).WithMessage("Title must not exceed 200 characters.");

        RuleFor(x => x.Content)
            .MaximumLength(MaxContentLength).WithMessage("Content must not exceed 2000 characters.");
    }

    private const int MaxTitleLength = 200;
    private const int MaxContentLength = 2000;
}

using ChatNotifyService.ABS.Dtos;
using ChatNotifyService.BLL.Validators;
using FluentValidation;

namespace ChatNotifyService.API.Extensions;

public static class ValidationExtension
{
    public static WebApplicationBuilder AddValidation(this WebApplicationBuilder builder)
    {
        builder.Services.AddScoped<IValidator<ChatCreateDto>, ChatCreateDtoValidator>();
        builder.Services.AddScoped<IValidator<MessageCreateDto>, MessageCreateDtoValidator>();
        builder.Services.AddScoped<IValidator<TaskCreateDto>, TaskCreateDtoValidator>();
        builder.Services.AddScoped<IValidator<NoteCreateDto>, NoteCreateDtoValidator>();
        builder.Services.AddScoped<IValidator<MemberDtoShort>, MemberDtoShortValidator>();

        return builder;
    }
}

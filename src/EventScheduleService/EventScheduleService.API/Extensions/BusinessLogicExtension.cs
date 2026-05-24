using EventScheduleService.ABS.IHelpers;
using EventScheduleService.ABS.IServices;
using EventScheduleService.API.Helpers;
using EventScheduleService.BLL.Services;

namespace EventScheduleService.API.Extensions;

public static class BusinessLogicExtension
{

    public static WebApplicationBuilder AddServices(this WebApplicationBuilder builder)
    {
        builder.Services.AddHttpContextAccessor();
        builder.Services.AddScoped<IGetCurrentUser, GetCurrentUser>();
        builder.Services.AddScoped<IEventModeratorService, EventModeratorService>();
        builder.Services.AddScoped<IEventService, EventService>();
        builder.Services.AddScoped<ISoloEventService, SoloEventService>();
        builder.Services.AddScoped<IRegularEventService, RegularEventService>();
        builder.Services.AddScoped<ISpaceEventSettingsService, SpaceEventSettingsService>();
        return builder;
    }
}

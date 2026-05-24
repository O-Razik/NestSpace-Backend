using EventScheduleService.ABS.Models;
using EventScheduleService.ABS.IRepositories;
using EventScheduleService.DAL.Data;
using EventScheduleService.DAL.Repositories;
using Microsoft.EntityFrameworkCore;

namespace EventScheduleService.API.Extensions;

public static class DbAccessExtension
{
    public static WebApplicationBuilder AddSqlDbContext(this WebApplicationBuilder builder)
    {
        var connectionString = builder.Configuration
            .GetConnectionString("DefaultConnection");
        builder.Services.AddDbContext<EventScheduleDbContext>(options =>
            options.UseNpgsql(connectionString, npgsqlOptions =>
            {
                npgsqlOptions.MapEnum<Day>("day");
                npgsqlOptions.MapEnum<Frequency>("frequency");
            }));
        return builder;
    }
    
    public static WebApplicationBuilder AddModels(this WebApplicationBuilder builder)
    {
        builder.Services.AddScoped<EventCategory>();
        builder.Services.AddScoped<SoloEvent>();
        builder.Services.AddScoped<EventTag>();
        builder.Services.AddScoped<RegularEvent>();
        return builder;
    }
    
    public static WebApplicationBuilder AddRepositories(this WebApplicationBuilder builder)
    {
        builder.Services.AddScoped<IEventCategoryRepository, EventCategoryRepository>();
        builder.Services.AddScoped<ISoloEventRepository, SoloEventRepository>();
        builder.Services.AddScoped<IEventTagRepository, EventTagRepository>();
        builder.Services.AddScoped<IRegularEventRepository, RegularEventRepository>();
        builder.Services.AddScoped<ISpaceEventSettingsRepository, SpaceEventSettingsRepository>();
        builder.Services.AddScoped<IEventModeratorRepository, EventModeratorRepository>();
        return builder;
    }
}

using System.Diagnostics;
using System.Text.Json.Serialization;
using UserSpaceService.ABS.IHelpers;
using UserSpaceService.API.Extensions;
using UserSpaceService.API.Filters;
using UserSpaceService.API.Middleware;
using UserSpaceService.BLL.Localization;
using NestSpace.Contracts.Json;

namespace UserSpaceService.API;

public static class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        var serviceName = builder.Environment.ApplicationName;
        var otlpEndpoint = builder.Configuration["OTEL_SERVICE_NAME"] ?? "not-configured";

        builder.Services.AddControllers(options =>
        {
            options.Filters.Add<FluentValidationFilter>();
        }).AddJsonOptions(o =>
        {
            o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
            o.JsonSerializerOptions.Converters.Add(new UtcDateTimeConverter());
            o.JsonSerializerOptions.Converters.Add(new UtcNullableDateTimeConverter());
        });
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerWithJwtAuth();

        builder.Services.AddSingleton<IDateTimeProvider, DateTimeProvider>();
        builder.Services.AddScoped<ILanguageContext, LanguageContext>();
        builder.Services.AddScoped<ITranslator, Translator>();
        builder.AddSqlDbContext()
            .AddModels()
            .AddRabbitMqServices()
            .AddRepositories()
            .AddServices()
            .AddValidation()
            .AddSerilog()
            .AddOpenTelemetry();
        
        builder.Services
            .AddAuthorization()
            .AddAllAuthentication(builder.Configuration)
            .AddHttpContextAccessor();

        
        var app = builder.Build();
        if (app.Environment.IsDevelopment())
        {
            app.UseSwaggerWithUi();
        }

        app.UseHttpsRedirection();
        app.UseStaticFiles();
        app.UseMiddleware<LanguageMiddleware>();
        app.UseMiddleware<GlobalExceptionHandlerMiddleware>();

        app.UseAuthentication();
        app.UseAuthorization();
        
        app.MapControllers();
        
        app.MapGet("/health", (IDateTimeProvider dateTimeProvider) =>
        {
            using var healthActivity = new ActivitySource("HealthCheck").StartActivity("HealthCheck");
            healthActivity?.SetTag("health.status", "healthy");

            return Results.Ok(new
            {
                status = "healthy",
                service = serviceName,
                timestamp = dateTimeProvider.UtcNow,
                otlpEndpoint
            });
        }).WithName("HealthCheck").WithOpenApi();

        app.Run();
    }
}

using System.Diagnostics;
using EventScheduleService.ABS.IHelpers;
using EventScheduleService.API.Extensions;
using EventScheduleService.API.Filters;
using EventScheduleService.API.Middleware;
using NestSpace.Contracts.Json;

namespace EventScheduleService.API;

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
        }).AddJsonOptions(options =>
        {
            options.JsonSerializerOptions.Converters.Add(new EventScheduleService.API.Helpers.TimeSpanJsonConverter());
            options.JsonSerializerOptions.Converters.Add(new UtcDateTimeConverter());
            options.JsonSerializerOptions.Converters.Add(new UtcNullableDateTimeConverter());
        });
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddJwtAuthentication(builder.Configuration);
        builder.Services.AddSwagger();

        builder.Services.AddSingleton<IDateTimeProvider, DateTimeProvider>();
        builder
            .AddSqlDbContext()
            .AddModels()
            .AddRepositories()
            .AddRabbitMqServices()
            .AddServices()
            .AddMappers()
            .AddValidation()
            .AddSerilog()
            .AddOpenTelemetry();

        builder.Services
            .AddAuthorization()
            .AddEndpointsApiExplorer();

        var app = builder.Build();

        if (app.Environment.IsDevelopment())
        {
            app.UseSwaggerWithUi();
        }

        app.UseHttpsRedirection();
        app.UseMiddleware<GlobalExceptionHandlerMiddleware>();

        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllers();

        app.MapGet("/health", () =>
        {
            using var healthActivity = new ActivitySource("HealthCheck").StartActivity("HealthCheck");
            var dateTimeProvider = app.Services.GetRequiredService<IDateTimeProvider>();
            healthActivity?.SetTag("health.status", "healthy");
            
            return Results.Ok(new { 
                status = "healthy", 
                service = serviceName, 
                timestamp = dateTimeProvider.UtcNow, 
                otlpEndpoint }); 
        }).WithName("HealthCheck").WithOpenApi();
        
        app.Run();
    }
}

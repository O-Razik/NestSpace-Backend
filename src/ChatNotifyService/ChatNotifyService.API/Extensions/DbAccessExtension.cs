using ChatNotifyService.ABS.IRepositories;
using ChatNotifyService.DAL.Data;
using ChatNotifyService.DAL.Repositories;

namespace ChatNotifyService.API.Extensions;

public static class DbAccessExtension
{
    public static WebApplicationBuilder AddNoSqlDbContext(this WebApplicationBuilder builder)
    {
        builder.Services.AddSingleton<ChatNotifyDbContext>(sp =>
        {
            var config = sp.GetRequiredService<IConfiguration>();
            var connectionString = config.GetConnectionString("MongoDb") ?? "mongodb://localhost:27017";
            return new ChatNotifyDbContext(connectionString, "ChatNotifyDb");
        });
        return builder;
    }

    public static WebApplicationBuilder AddRepositories(this WebApplicationBuilder builder)
    {
        builder.Services.AddScoped<IChatRepository, ChatRepository>();
        builder.Services.AddScoped<IChatMemberRepository, ChatMemberRepository>();
        builder.Services.AddScoped<IMessageRepository, MessageRepository>();
        builder.Services.AddScoped<IMessageReadRepository, MessageReadRepository>();
        builder.Services.AddScoped<ISpaceActivityLogRepository, SpaceActivityLogRepository>();

        builder.Services.AddScoped<ITaskRepository, TaskRepository>();
        builder.Services.AddScoped<ISimpleNoteRepository, SimpleNoteRepository>();
        builder.Services.AddScoped<IFileNoteRepository, FileNoteRepository>();
        builder.Services.AddScoped<INotificationRepository, NotificationRepository>();

        return builder;
    }
}

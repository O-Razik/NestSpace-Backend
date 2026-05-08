using ChatNotifyService.ABS.Models;
using MongoDB.Driver;

namespace ChatNotifyService.DAL.Data;

public class ChatNotifyDbContext
{
    private readonly IMongoDatabase _database;

    public ChatNotifyDbContext(string connectionString, string databaseName)
    {
        var client = new MongoClient(connectionString);
        _database = client.GetDatabase(databaseName);
    }
    
    public IMongoCollection<Chat> Chats =>
        _database.GetCollection<Chat>("Chats");

    public IMongoCollection<Message> Messages =>
        _database.GetCollection<Message>("Messages");

    public IMongoCollection<TaskItem> Tasks =>
        _database.GetCollection<TaskItem>("Tasks");

    public IMongoCollection<SimpleNote> Notes =>
        _database.GetCollection<SimpleNote>("Notes");

    public IMongoCollection<FileNote> FileNotes =>
        _database.GetCollection<FileNote>("FileNotes");

    public IMongoCollection<Notification> Notifications =>
        _database.GetCollection<Notification>("Notifications");

    public IMongoCollection<SpaceActivityLog> ActivityLogs =>
        _database.GetCollection<SpaceActivityLog>("ActivityLogs");

    public async Task CreateIndexesAsync()
    {
        var messageIndex = Builders<Message>.IndexKeys.Ascending(m => m.ChatId);
        await Messages.Indexes.CreateOneAsync(new CreateIndexModel<Message>(messageIndex));

        var notificationIndex = Builders<Notification>.IndexKeys.Ascending(n => n.UserId);
        await Notifications.Indexes.CreateOneAsync(new CreateIndexModel<Notification>(notificationIndex));

        var taskIndex = Builders<TaskItem>.IndexKeys.Ascending(t => t.SpaceId);
        await Tasks.Indexes.CreateOneAsync(new CreateIndexModel<TaskItem>(taskIndex));
    }
}

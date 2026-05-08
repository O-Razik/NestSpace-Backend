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
    
    // --- Messenger ---
    public IMongoCollection<Chat> Chats => 
        _database.GetCollection<Chat>("Chats");

    public IMongoCollection<Message> Messages => 
        _database.GetCollection<Message>("Messages");

    // --- Productivity (Завдання та Нотатки) ---
    public IMongoCollection<TaskItem> Tasks => 
        _database.GetCollection<TaskItem>("Tasks");

    public IMongoCollection<Note> Notes => 
        _database.GetCollection<Note>("Notes");

    // --- System & Notifications ---
    public IMongoCollection<Notification> Notifications => 
        _database.GetCollection<Notification>("Notifications");

    public IMongoCollection<SpaceActivityLog> ActivityLogs => 
        _database.GetCollection<SpaceActivityLog>("ActivityLogs");
    
    public async Task CreateIndexesAsync()
    {
        // Індекс для швидкого пошуку повідомлень у чаті
        var messageIndex = Builders<Message>.IndexKeys.Ascending(m => m.ChatId);
        await Messages.Indexes.CreateOneAsync(new CreateIndexModel<Message>(messageIndex));

        // Індекс для пошуку сповіщень конкретного користувача
        var notificationIndex = Builders<Notification>.IndexKeys.Ascending(n => n.UserId);
        await Notifications.Indexes.CreateOneAsync(new CreateIndexModel<Notification>(notificationIndex));

        // Індекс для пошуку завдань у конкретному просторі (Space)
        var taskIndex = Builders<TaskItem>.IndexKeys.Ascending(t => t.SpaceId);
        await Tasks.Indexes.CreateOneAsync(new CreateIndexModel<TaskItem>(taskIndex));
    }
}

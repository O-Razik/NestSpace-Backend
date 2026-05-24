namespace ChatNotifyService.ABS.Dtos;

public class MessageReadDto
{
    public Guid ReaderId { get; set; }

    public DateTimeOffset ReadAt { get; set; }
}

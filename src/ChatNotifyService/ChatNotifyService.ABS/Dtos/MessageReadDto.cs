namespace ChatNotifyService.ABS.Dtos;

public class MessageReadDto
{
    public Guid ReaderId { get; set; }

    public DateTime ReadAt { get; set; }
}

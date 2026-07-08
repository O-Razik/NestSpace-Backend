using ChatNotifyService.ABS.Enums;

namespace ChatNotifyService.ABS.Dtos;

public class ChatDtoShort
{
    public Guid Id { get; set; }

    public Guid SpaceId { get; set; }

    public string Name { get; set; } = string.Empty;

    public ChatType ChatType { get; set; } = ChatType.Regular;
}

public class ChatDto : ChatDtoShort
{
    public ICollection<MemberDto> Members { get; set; } = new List<MemberDto>();
}

public class ChatCreateDto
{
    public Guid SpaceId { get; set; }

    public string Name { get; set; } = string.Empty;

    public ChatType ChatType { get; set; } = ChatType.Regular;

    public ICollection<MemberCreateDto> Members { get; set; } = new List<MemberCreateDto>();
}

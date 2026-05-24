using System.ComponentModel.DataAnnotations.Schema;

namespace EventScheduleService.ABS.Models;

public class EventModerator
{
    [Column("space_id")]
    public Guid SpaceId { get; set; }
    
    [Column("user_id")]
    public Guid UserId { get; set; }
}

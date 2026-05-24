using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EventScheduleService.ABS.Models;

public class EventCategory
{
    [Key]
    [Column("event_id")]
    public Guid Id { get; set; }
    
    [Column("space_id")]
    public Guid SpaceId { get; set; }
    
    [Column("tittle")]
    [MaxLength(255)]
    public string Title { get; set; } = string.Empty;
    
    [Column("description")]
    [MaxLength(255)]
    public string Description { get; set; } = string.Empty;

    [Column("color")]
    [MaxLength(50)]
    public string Color { get; set; } = "#22d3ee";

    [Column("icon")]
    [MaxLength(100)]
    public string Icon { get; set; } = "ri-stack-line";

    public ICollection<SoloEvent> SoloEvents { get; set; } = new List<SoloEvent>();
    
    public ICollection<RegularEvent> RegularEvents { get; set; } = new List<RegularEvent>();
}

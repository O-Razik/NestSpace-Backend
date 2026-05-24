using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EventScheduleService.ABS.Models;

public class SpaceEventSettings
{
    [Key]
    [Column("space_id")]
    public Guid SpaceId { get; set; }

    [Column("numerator_week_start")]
    public DateTime NumeratorWeekStart { get; set; }
}

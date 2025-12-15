using System.ComponentModel.DataAnnotations;

namespace BlazorApp.Models;

public class Event
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    public string Title { get; set; } = string.Empty;

    public DateTime Start { get; set; }
    public DateTime End { get; set; }

    public string? Description { get; set; }

    public TimeSlot Slot => new TimeSlot
    {
        Start = Start,
        End = End
    };
}

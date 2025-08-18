using System.ComponentModel.DataAnnotations;

namespace TheGathering.Domain.Entities;

public class Event
{
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string? Description { get; set; }

    [MaxLength(500)]
    public string? Location { get; set; }

    public DateTimeOffset ScheduledAt { get; set; }

    // Owner (ASP.NET Identity user id as string)
    [Required]
    public string OwnerId { get; set; } = string.Empty;

    public ICollection<Attendance> Attendees { get; set; } = new List<Attendance>();
}

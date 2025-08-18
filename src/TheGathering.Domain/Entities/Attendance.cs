using System.ComponentModel.DataAnnotations;

namespace TheGathering.Domain.Entities;

public class Attendance
{
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    public Guid EventId { get; set; }
    public Event? Event { get; set; }

    // Attendee (ASP.NET Identity user id as string)
    [Required]
    public string UserId { get; set; } = string.Empty;

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}

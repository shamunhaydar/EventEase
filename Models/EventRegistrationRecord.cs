namespace EventEase.Models;

public class EventRegistrationRecord
{
    public int EventId { get; set; }

    public string EventName { get; set; } = string.Empty;

    public string RegistrantName { get; set; } = string.Empty;

    public string RegistrantEmail { get; set; } = string.Empty;

    public int AttendeeCount { get; set; }

    public int CheckedInAttendees { get; set; }

    public DateTimeOffset RegisteredAtUtc { get; set; }
}
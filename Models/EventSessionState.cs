namespace EventEase.Models;

public class EventSessionState
{
    public string PreferredName { get; set; } = string.Empty;

    public string PreferredEmail { get; set; } = string.Empty;

    public int? LastViewedEventId { get; set; }

    public DateTimeOffset LastActivityUtc { get; set; } = DateTimeOffset.UtcNow;

    public List<EventRegistrationRecord> Registrations { get; set; } = [];
}
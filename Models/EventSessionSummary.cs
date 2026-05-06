namespace EventEase.Models;

public class EventSessionSummary
{
    public string PreferredName { get; init; } = string.Empty;

    public string PreferredEmail { get; init; } = string.Empty;

    public int? LastViewedEventId { get; init; }

    public DateTimeOffset LastActivityUtc { get; init; }

    public int RegisteredEventCount { get; init; }

    public int ReservedAttendeeCount { get; init; }

    public int CheckedInAttendeeCount { get; init; }
}
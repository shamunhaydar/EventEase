namespace EventEase.Models;

public class EventAttendanceSummary
{
    public int EventId { get; init; }

    public int RegistrationCount { get; init; }

    public int ReservedAttendees { get; init; }

    public int CheckedInAttendees { get; init; }

    public bool IsRegistered { get; init; }

    public bool IsFullyCheckedIn => ReservedAttendees > 0 && CheckedInAttendees >= ReservedAttendees;
}
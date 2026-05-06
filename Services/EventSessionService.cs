using System.ComponentModel.DataAnnotations;
using EventEase.Models;

namespace EventEase.Services;

public class EventSessionService(IEventSessionStore store)
{
    private EventSessionState sessionState = new();
    private bool isInitialized;

    public event Action? StateChanged;

    public async Task EnsureInitializedAsync(CancellationToken cancellationToken = default)
    {
        if (isInitialized)
        {
            return;
        }

        try
        {
            sessionState = await store.LoadAsync(cancellationToken) ?? new EventSessionState();
        }
        catch
        {
            sessionState = new EventSessionState();
        }

        sessionState.Registrations ??= [];
        isInitialized = true;
        NotifyStateChanged();
    }

    public EventRegistrationInput CreateRegistrationDraft()
    {
        return new EventRegistrationInput
        {
            Name = sessionState.PreferredName,
            Email = sessionState.PreferredEmail,
            AttendeeCount = 1
        };
    }

    public EventRegistrationRecord? GetRegistration(int eventId)
    {
        return sessionState.Registrations.FirstOrDefault(registration => registration.EventId == eventId);
    }

    public EventAttendanceSummary GetAttendanceSummary(int eventId)
    {
        EventRegistrationRecord? registration = GetRegistration(eventId);

        return new EventAttendanceSummary
        {
            EventId = eventId,
            RegistrationCount = registration is null ? 0 : 1,
            ReservedAttendees = registration?.AttendeeCount ?? 0,
            CheckedInAttendees = registration?.CheckedInAttendees ?? 0,
            IsRegistered = registration is not null
        };
    }

    public EventSessionSummary GetSessionSummary()
    {
        return new EventSessionSummary
        {
            PreferredName = sessionState.PreferredName,
            PreferredEmail = sessionState.PreferredEmail,
            LastViewedEventId = sessionState.LastViewedEventId,
            LastActivityUtc = sessionState.LastActivityUtc,
            RegisteredEventCount = sessionState.Registrations.Count,
            ReservedAttendeeCount = sessionState.Registrations.Sum(registration => registration.AttendeeCount),
            CheckedInAttendeeCount = sessionState.Registrations.Sum(registration => registration.CheckedInAttendees)
        };
    }

    public async Task<IReadOnlyList<ValidationResult>> RegisterAsync(
        EventInfo eventInfo,
        EventRegistrationInput registration,
        CancellationToken cancellationToken = default)
    {
        EventRegistrationInput normalizedRegistration = NormalizeRegistration(registration);
        List<ValidationResult> validationResults = ValidateRegistration(normalizedRegistration);
        if (validationResults.Count > 0)
        {
            return validationResults;
        }

        EventRegistrationRecord record = new()
        {
            EventId = eventInfo.Id,
            EventName = eventInfo.Name,
            RegistrantName = normalizedRegistration.Name,
            RegistrantEmail = normalizedRegistration.Email,
            AttendeeCount = normalizedRegistration.AttendeeCount,
            CheckedInAttendees = 0,
            RegisteredAtUtc = DateTimeOffset.UtcNow
        };

        int existingIndex = sessionState.Registrations.FindIndex(existing => existing.EventId == eventInfo.Id);
        if (existingIndex >= 0)
        {
            record.CheckedInAttendees = Math.Min(
                sessionState.Registrations[existingIndex].CheckedInAttendees,
                record.AttendeeCount);
            sessionState.Registrations[existingIndex] = record;
        }
        else
        {
            sessionState.Registrations.Add(record);
        }

        sessionState.PreferredName = record.RegistrantName;
        sessionState.PreferredEmail = record.RegistrantEmail;
        sessionState.LastViewedEventId = eventInfo.Id;
        sessionState.LastActivityUtc = DateTimeOffset.UtcNow;

        registration.Name = normalizedRegistration.Name;
        registration.Email = normalizedRegistration.Email;
        registration.AttendeeCount = normalizedRegistration.AttendeeCount;

        await SaveStateAsync(cancellationToken);
        NotifyStateChanged();
        return [];
    }

    public async Task SetAttendanceAsync(int eventId, int checkedInAttendees, CancellationToken cancellationToken = default)
    {
        EventRegistrationRecord? registration = GetRegistration(eventId);
        if (registration is null)
        {
            return;
        }

        registration.CheckedInAttendees = Math.Clamp(checkedInAttendees, 0, registration.AttendeeCount);
        sessionState.LastViewedEventId = eventId;
        sessionState.LastActivityUtc = DateTimeOffset.UtcNow;

        await SaveStateAsync(cancellationToken);
        NotifyStateChanged();
    }

    public async Task TrackEventViewAsync(int? eventId, CancellationToken cancellationToken = default)
    {
        sessionState.LastViewedEventId = eventId;
        sessionState.LastActivityUtc = DateTimeOffset.UtcNow;
        await SaveStateAsync(cancellationToken);
        NotifyStateChanged();
    }

    private static EventRegistrationInput NormalizeRegistration(EventRegistrationInput registration)
    {
        return new EventRegistrationInput
        {
            Name = registration.Name.Trim(),
            Email = registration.Email.Trim(),
            AttendeeCount = registration.AttendeeCount
        };
    }

    private static List<ValidationResult> ValidateRegistration(EventRegistrationInput registration)
    {
        ValidationContext validationContext = new(registration);
        List<ValidationResult> validationResults = [];
        Validator.TryValidateObject(registration, validationContext, validationResults, validateAllProperties: true);
        return validationResults;
    }

    private async Task SaveStateAsync(CancellationToken cancellationToken)
    {
        try
        {
            await store.SaveAsync(sessionState, cancellationToken);
        }
        catch
        {
        }
    }

    private void NotifyStateChanged() => StateChanged?.Invoke();
}
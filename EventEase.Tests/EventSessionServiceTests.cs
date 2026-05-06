using EventEase.Models;
using EventEase.Services;

namespace EventEase.Tests;

public class EventSessionServiceTests
{
    [Fact]
    public async Task EnsureInitializedAsync_LoadsPersistedSession()
    {
        InMemoryEventSessionStore store = new()
        {
            State = new EventSessionState
            {
                PreferredName = "Jordan Lee",
                PreferredEmail = "jordan@example.com",
                LastViewedEventId = 2,
                LastActivityUtc = new DateTimeOffset(2026, 5, 5, 10, 0, 0, TimeSpan.Zero),
                Registrations =
                [
                    new EventRegistrationRecord
                    {
                        EventId = 2,
                        EventName = "Spring Product Launch",
                        RegistrantName = "Jordan Lee",
                        RegistrantEmail = "jordan@example.com",
                        AttendeeCount = 3,
                        CheckedInAttendees = 1,
                        RegisteredAtUtc = new DateTimeOffset(2026, 5, 5, 9, 0, 0, TimeSpan.Zero)
                    }
                ]
            }
        };

        EventSessionService service = new(store);

        await service.EnsureInitializedAsync();

        EventSessionSummary summary = service.GetSessionSummary();
        Assert.Equal("Jordan Lee", summary.PreferredName);
        Assert.Equal("jordan@example.com", summary.PreferredEmail);
        Assert.Equal(2, summary.LastViewedEventId);
        Assert.Equal(1, summary.RegisteredEventCount);
        Assert.Equal(3, summary.ReservedAttendeeCount);
        Assert.Equal(1, summary.CheckedInAttendeeCount);
    }

    [Fact]
    public async Task EnsureInitializedAsync_FallsBackToEmptySession_WhenStoreLoadFails()
    {
        EventSessionService service = new(new ThrowingEventSessionStore(throwOnLoad: true, throwOnSave: false));

        await service.EnsureInitializedAsync();

        EventSessionSummary summary = service.GetSessionSummary();
        Assert.Equal(string.Empty, summary.PreferredName);
        Assert.Equal(string.Empty, summary.PreferredEmail);
        Assert.Equal(0, summary.RegisteredEventCount);
    }

    [Fact]
    public async Task RegisterAsync_ReturnsValidationErrors_ForInvalidInput()
    {
        EventSessionService service = new(new InMemoryEventSessionStore());
        await service.EnsureInitializedAsync();

        IReadOnlyList<System.ComponentModel.DataAnnotations.ValidationResult> results = await service.RegisterAsync(
            CreateEvent(),
            new EventRegistrationInput
            {
                Name = string.Empty,
                Email = "invalid-email",
                AttendeeCount = 0
            });

        Assert.NotEmpty(results);
        Assert.Contains(results, result => result.MemberNames.Contains(nameof(EventRegistrationInput.Name)));
        Assert.Contains(results, result => result.MemberNames.Contains(nameof(EventRegistrationInput.Email)));
        Assert.Contains(results, result => result.MemberNames.Contains(nameof(EventRegistrationInput.AttendeeCount)));
    }

    [Fact]
    public async Task RegisterAsync_SavesRegistrationAndPreferredUserDetails()
    {
        InMemoryEventSessionStore store = new();
        EventSessionService service = new(store);
        await service.EnsureInitializedAsync();

        IReadOnlyList<System.ComponentModel.DataAnnotations.ValidationResult> results = await service.RegisterAsync(
            CreateEvent(),
            new EventRegistrationInput
            {
                Name = "Taylor Morgan",
                Email = "taylor@example.com",
                AttendeeCount = 4
            });

        Assert.Empty(results);

        EventRegistrationRecord? registration = service.GetRegistration(1);
        Assert.NotNull(registration);
        Assert.Equal("Taylor Morgan", registration!.RegistrantName);
        Assert.Equal("taylor@example.com", registration.RegistrantEmail);
        Assert.Equal(4, registration.AttendeeCount);

        Assert.NotNull(store.LastSavedState);
        Assert.Equal("Taylor Morgan", store.LastSavedState!.PreferredName);
        Assert.Equal("taylor@example.com", store.LastSavedState.PreferredEmail);
        Assert.Single(store.LastSavedState.Registrations);
    }

    [Fact]
    public async Task RegisterAsync_TrimsInputBeforeValidationAndPersistence()
    {
        EventSessionService service = new(new InMemoryEventSessionStore());
        await service.EnsureInitializedAsync();

        IReadOnlyList<System.ComponentModel.DataAnnotations.ValidationResult> results = await service.RegisterAsync(
            CreateEvent(),
            new EventRegistrationInput
            {
                Name = "  Taylor Morgan  ",
                Email = "  taylor@example.com  ",
                AttendeeCount = 2
            });

        Assert.Empty(results);

        EventRegistrationRecord? registration = service.GetRegistration(1);
        Assert.NotNull(registration);
        Assert.Equal("Taylor Morgan", registration!.RegistrantName);
        Assert.Equal("taylor@example.com", registration.RegistrantEmail);
    }

    [Fact]
    public async Task SetAttendanceAsync_ClampsCheckedInAttendees_ToReservedSeats()
    {
        EventSessionService service = new(new InMemoryEventSessionStore());
        await service.EnsureInitializedAsync();
        await service.RegisterAsync(
            CreateEvent(),
            new EventRegistrationInput
            {
                Name = "Alex Rivera",
                Email = "alex@example.com",
                AttendeeCount = 2
            });

        await service.SetAttendanceAsync(1, 10);

        EventAttendanceSummary attendance = service.GetAttendanceSummary(1);
        Assert.Equal(2, attendance.ReservedAttendees);
        Assert.Equal(2, attendance.CheckedInAttendees);
        Assert.True(attendance.IsFullyCheckedIn);
    }

    [Fact]
    public async Task TrackEventViewAsync_UpdatesLastViewedEvent()
    {
        InMemoryEventSessionStore store = new();
        EventSessionService service = new(store);
        await service.EnsureInitializedAsync();

        await service.TrackEventViewAsync(3);

        Assert.Equal(3, service.GetSessionSummary().LastViewedEventId);
        Assert.NotNull(store.LastSavedState);
        Assert.Equal(3, store.LastSavedState!.LastViewedEventId);
    }

    [Fact]
    public async Task RegisterAsync_KeepsInMemoryState_WhenStoreSaveFails()
    {
        EventSessionService service = new(new ThrowingEventSessionStore(throwOnLoad: false, throwOnSave: true));
        await service.EnsureInitializedAsync();

        IReadOnlyList<System.ComponentModel.DataAnnotations.ValidationResult> results = await service.RegisterAsync(
            CreateEvent(),
            new EventRegistrationInput
            {
                Name = "Alex Rivera",
                Email = "alex@example.com",
                AttendeeCount = 2
            });

        Assert.Empty(results);
        Assert.NotNull(service.GetRegistration(1));
        Assert.Equal(1, service.GetSessionSummary().RegisteredEventCount);
    }

    private static EventInfo CreateEvent()
    {
        return new EventInfo
        {
            Id = 1,
            Name = "Leadership Summit 2026",
            Date = new DateTime(2026, 6, 12),
            Location = "Seattle Convention Center",
            Description = "Executive leadership event"
        };
    }

    private sealed class InMemoryEventSessionStore : IEventSessionStore
    {
        public EventSessionState? State { get; set; }

        public EventSessionState? LastSavedState { get; private set; }

        public Task<EventSessionState?> LoadAsync(CancellationToken cancellationToken = default)
        {
            return Task.FromResult(Clone(State));
        }

        public Task SaveAsync(EventSessionState state, CancellationToken cancellationToken = default)
        {
            LastSavedState = Clone(state);
            State = Clone(state);
            return Task.CompletedTask;
        }

        private static EventSessionState? Clone(EventSessionState? state)
        {
            if (state is null)
            {
                return null;
            }

            return new EventSessionState
            {
                PreferredName = state.PreferredName,
                PreferredEmail = state.PreferredEmail,
                LastViewedEventId = state.LastViewedEventId,
                LastActivityUtc = state.LastActivityUtc,
                Registrations = state.Registrations
                    .Select(registration => new EventRegistrationRecord
                    {
                        EventId = registration.EventId,
                        EventName = registration.EventName,
                        RegistrantName = registration.RegistrantName,
                        RegistrantEmail = registration.RegistrantEmail,
                        AttendeeCount = registration.AttendeeCount,
                        CheckedInAttendees = registration.CheckedInAttendees,
                        RegisteredAtUtc = registration.RegisteredAtUtc
                    })
                    .ToList()
            };
        }
    }

    private sealed class ThrowingEventSessionStore(bool throwOnLoad, bool throwOnSave) : IEventSessionStore
    {
        public Task<EventSessionState?> LoadAsync(CancellationToken cancellationToken = default)
        {
            if (throwOnLoad)
            {
                throw new InvalidOperationException("Load failed.");
            }

            return Task.FromResult<EventSessionState?>(null);
        }

        public Task SaveAsync(EventSessionState state, CancellationToken cancellationToken = default)
        {
            if (throwOnSave)
            {
                throw new InvalidOperationException("Save failed.");
            }

            return Task.CompletedTask;
        }
    }
}
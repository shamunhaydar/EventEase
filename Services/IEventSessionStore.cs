using EventEase.Models;

namespace EventEase.Services;

public interface IEventSessionStore
{
    Task<EventSessionState?> LoadAsync(CancellationToken cancellationToken = default);

    Task SaveAsync(EventSessionState state, CancellationToken cancellationToken = default);
}
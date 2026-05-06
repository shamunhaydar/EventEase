using System.Text.Json;
using EventEase.Models;
using Microsoft.JSInterop;

namespace EventEase.Services;

public class BrowserEventSessionStore(IJSRuntime jsRuntime) : IEventSessionStore
{
    private const string StorageKey = "eventease.session.v1";
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web);

    public async Task<EventSessionState?> LoadAsync(CancellationToken cancellationToken = default)
    {
        string? payload = await jsRuntime.InvokeAsync<string?>(
            "eventEaseSessionStore.get",
            cancellationToken,
            StorageKey);

        if (string.IsNullOrWhiteSpace(payload))
        {
            return null;
        }

        return JsonSerializer.Deserialize<EventSessionState>(payload, SerializerOptions);
    }

    public Task SaveAsync(EventSessionState state, CancellationToken cancellationToken = default)
    {
        string payload = JsonSerializer.Serialize(state, SerializerOptions);
        return jsRuntime.InvokeVoidAsync(
            "eventEaseSessionStore.set",
            cancellationToken,
            StorageKey,
            payload).AsTask();
    }
}
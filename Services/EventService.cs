using GroovEcoBlazor.Models;

namespace GroovEcoBlazor.Services;

public class EventService
{
    private readonly EventInfo[] baseEvents =
    [
        new()
        {
            Id = 1,
            Name = "Leadership Summit 2026",
            Date = new DateTime(2026, 6, 12),
            Location = "Seattle Convention Center",
            Description = "A one-day summit for executives focused on leadership strategy and innovation."
        },
        new()
        {
            Id = 2,
            Name = "Spring Product Launch",
            Date = new DateTime(2026, 7, 8),
            Location = "Austin Tech Hub",
            Description = "An evening launch event featuring demos, networking, and product announcements."
        },
        new()
        {
            Id = 3,
            Name = "Community Gala",
            Date = new DateTime(2026, 9, 21),
            Location = "Grand Ballroom, Chicago",
            Description = "A formal fundraising gala with dinner, speakers, and entertainment."
        },
    ];

    private readonly Dictionary<int, IReadOnlyList<EventInfo>> eventCache = new();

    public EventService()
    {
        eventCache[baseEvents.Length] = baseEvents;
    }

    public IReadOnlyList<EventInfo> GetEvents(int requestedCount = 0)
    {
        int count = requestedCount <= 0 ? baseEvents.Length : requestedCount;

        if (eventCache.TryGetValue(count, out IReadOnlyList<EventInfo>? cachedEvents))
        {
            return cachedEvents;
        }

        EventInfo[] generatedEvents = Enumerable.Range(1, count)
            .Select(CreateEventForId)
            .Where(eventInfo => eventInfo is not null)
            .Cast<EventInfo>()
            .ToArray();

        eventCache[count] = generatedEvents;

        return generatedEvents;
    }

    public EventInfo? GetEventById(int id) => CreateEventForId(id);

    private EventInfo? CreateEventForId(int id)
    {
        if (id <= 0)
        {
            return null;
        }

        EventInfo template = baseEvents[(id - 1) % baseEvents.Length];
        int cycle = ((id - 1) / baseEvents.Length) + 1;
        string suffix = cycle == 1 ? string.Empty : $" #{cycle}";

        return new EventInfo
        {
            Id = id,
            Name = $"{template.Name}{suffix}",
            Date = template.Date.AddDays((cycle - 1) * 14),
            Location = template.Location,
            Description = cycle == 1
                ? template.Description
                : $"{template.Description} Session {cycle} is generated for large-list performance testing."
        };
    }
}
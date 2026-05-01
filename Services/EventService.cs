using GroovEcoBlazor.Models;

namespace GroovEcoBlazor.Services;

public class EventService
{
    private readonly List<EventInfo> events =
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
        }
    ];

    public IReadOnlyList<EventInfo> GetEvents() => events;

    public EventInfo? GetEventById(int id) => events.FirstOrDefault(eventInfo => eventInfo.Id == id);
}
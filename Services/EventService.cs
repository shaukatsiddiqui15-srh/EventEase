using EventEase.Models;

namespace EventEase.Services
{
    public class EventService
    {
        private List<Event> events = new();
        private int eventIdCounter = 1;

        public EventService()
        {
            InitializeEvents();
        }

        private void InitializeEvents()
        {
            events.Add(new Event
            {
                Id = eventIdCounter++,
                Title = "Tech Conference 2026",
                Description = "Annual technology conference with industry experts",
                Date = new DateTime(2026, 3, 15),
                Location = "Convention Center, San Francisco",
                MaxCapacity = 500,
                RegisteredCount = 245,
                ImageUrl = "https://via.placeholder.com/400x300?text=Tech+Conference"
            });

            events.Add(new Event
            {
                Id = eventIdCounter++,
                Title = "Web Development Workshop",
                Description = "Hands-on workshop for modern web development",
                Date = new DateTime(2026, 2, 20),
                Location = "Tech Hub, New York",
                MaxCapacity = 50,
                RegisteredCount = 48,
                ImageUrl = "https://via.placeholder.com/400x300?text=Web+Dev+Workshop"
            });

            events.Add(new Event
            {
                Id = eventIdCounter++,
                Title = "Networking Mixer",
                Description = "Connect with professionals in the tech industry",
                Date = new DateTime(2026, 2, 28),
                Location = "Downtown Bar, Seattle",
                MaxCapacity = 100,
                RegisteredCount = 67,
                ImageUrl = "https://via.placeholder.com/400x300?text=Networking+Mixer"
            });
        }

        public Task<List<Event>> GetAllEventsAsync()
        {
            return Task.FromResult(events);
        }

        public Task<Event> GetEventByIdAsync(int id)
        {
            var @event = events.FirstOrDefault(e => e.Id == id);
            return Task.FromResult(@event);
        }

        public Task<Event> CreateEventAsync(Event @event)
        {
            @event.Id = eventIdCounter++;
            events.Add(@event);
            return Task.FromResult(@event);
        }

        public Task<bool> UpdateEventAsync(Event @event)
        {
            var existingEvent = events.FirstOrDefault(e => e.Id == @event.Id);
            if (existingEvent == null)
                return Task.FromResult(false);

            existingEvent.Title = @event.Title;
            existingEvent.Description = @event.Description;
            existingEvent.Date = @event.Date;
            existingEvent.Location = @event.Location;
            existingEvent.MaxCapacity = @event.MaxCapacity;
            existingEvent.ImageUrl = @event.ImageUrl;

            return Task.FromResult(true);
        }

        public Task<bool> DeleteEventAsync(int id)
        {
            var @event = events.FirstOrDefault(e => e.Id == id);
            if (@event == null)
                return Task.FromResult(false);

            events.Remove(@event);
            return Task.FromResult(true);
        }
    }
}

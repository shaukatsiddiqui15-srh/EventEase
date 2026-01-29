using EventEase.Models;

namespace EventEase.Services
{
    public class RegistrationService
    {
        private List<Registration> registrations = new();
        private List<User> users = new();
        private int registrationIdCounter = 1;
        private int userIdCounter = 1;

        public Task<User> RegisterUserAsync(User user)
        {
            if (string.IsNullOrWhiteSpace(user.Email) || string.IsNullOrWhiteSpace(user.FullName))
                throw new ArgumentException("Email and FullName are required");

            user.Id = userIdCounter++;
            user.RegistrationDate = DateTime.Now;
            users.Add(user);
            return Task.FromResult(user);
        }

        public Task<Registration> RegisterUserToEventAsync(int userId, int eventId)
        {
            if (registrations.Any(r => r.UserId == userId && r.EventId == eventId))
                throw new InvalidOperationException("User is already registered for this event");

            var registration = new Registration
            {
                Id = registrationIdCounter++,
                UserId = userId,
                EventId = eventId,
                RegistrationDate = DateTime.Now,
                HasAttended = false
            };

            registrations.Add(registration);
            return Task.FromResult(registration);
        }

        public Task<List<Registration>> GetUserRegistrationsAsync(int userId)
        {
            var userRegistrations = registrations.Where(r => r.UserId == userId).ToList();
            return Task.FromResult(userRegistrations);
        }

        public Task<bool> MarkAttendanceAsync(int registrationId, bool attended)
        {
            var registration = registrations.FirstOrDefault(r => r.Id == registrationId);
            if (registration == null)
                return Task.FromResult(false);

            registration.HasAttended = attended;
            return Task.FromResult(true);
        }

        public Task<List<Registration>> GetEventAttendanceAsync(int eventId)
        {
            var eventRegistrations = registrations.Where(r => r.EventId == eventId).ToList();
            return Task.FromResult(eventRegistrations);
        }
    }
}

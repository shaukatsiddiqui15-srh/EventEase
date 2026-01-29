using EventEase.Models;

namespace EventEase.Services
{
    public class SessionService
    {
        private User currentUser;
        public event Action OnSessionChanged;

        public Task<bool> LoginAsync(User user)
        {
            if (user == null)
                return Task.FromResult(false);

            currentUser = user;
            OnSessionChanged?.Invoke();
            return Task.FromResult(true);
        }

        public Task LogoutAsync()
        {
            currentUser = null;
            OnSessionChanged?.Invoke();
            return Task.CompletedTask;
        }

        public Task<User> GetCurrentUserAsync()
        {
            return Task.FromResult(currentUser);
        }

        public Task<bool> IsUserLoggedInAsync()
        {
            return Task.FromResult(currentUser != null);
        }
    }
}

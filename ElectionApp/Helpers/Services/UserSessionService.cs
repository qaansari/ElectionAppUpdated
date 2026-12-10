using Blazored.LocalStorage;
using Radzen;

namespace ElectionApp.Helpers.Services
{
    public class UserSessionService
    {
        private readonly ILocalStorageService _localStorage;
        private readonly ILogger<UserSessionService> _logger;
        private readonly string _Title = "UserSessionService";
        private string? _cachedToken;
        public UserSessionService(ILocalStorageService localStorage, ILogger<UserSessionService> logger)
        {
            _localStorage = localStorage;
            _logger = logger;
        }
        public void SetToken(string token)
        {
            _cachedToken = token;
        }
        public async Task<string?> GetTokenAsync()
        {
            if (!string.IsNullOrEmpty(_cachedToken))
            {
                return _cachedToken;
            }
            try
            {
                _cachedToken = await _localStorage.GetItemAsStringAsync("TokenKey");
            }
            catch (Exception ex)
            {

               _logger.LogError($"Error occured at GetTokenAsync() in {_Title} due to: {ex.Message}");
            }
            return _cachedToken;
        }
        public void ClearToken()
        {
            _cachedToken = null;
        }
    }
}

using ElectionApp.Helpers.Services;
using System.Net.Http.Headers;

namespace ElectionApp.Helpers
{
    public class JwtAuthorizationHandler : DelegatingHandler
    {
        public static readonly HttpRequestOptionsKey<bool> RequireJwtKey = new("RequireJwt");
        private readonly UserSessionService _userSession;

        public JwtAuthorizationHandler(UserSessionService userSession)
        {
            _userSession = userSession;
        }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            var requireJwt = !request.Options.TryGetValue(RequireJwtKey, out var flag) || flag;

            if (requireJwt)
            {
                var token = await _userSession.GetTokenAsync();
                if (!string.IsNullOrWhiteSpace(token))
                {
                    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
                }
            }

            return await base.SendAsync(request, cancellationToken);
        }
    }
}
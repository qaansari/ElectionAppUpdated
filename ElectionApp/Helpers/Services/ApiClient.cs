using ElectionApp.Helpers.Interfaces;
using Newtonsoft.Json;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace ElectionApp.Helpers.Services
{
    public class ApiClient : IApiClient
    {
        private readonly HttpClient _httpClient;
        private readonly UserSessionService _userSession;

        public ApiClient(HttpClient httpClient, UserSessionService userSession)
        {
            _httpClient = httpClient;
            _userSession = userSession;
        }

        public async Task<ResponseBaseModel<Res>> GetRequest<Res>(string requestPath, bool isJwtRequired = true)
        {
            try
            {
                using var request = new HttpRequestMessage(HttpMethod.Get, requestPath);
                var authError = await AttachAuthHeaderAsync<Res>(request, isJwtRequired);
                if (authError != null) return authError;

                using var response = await _httpClient.SendAsync(request);
                return await ParseResponse<Res>(response);
            }
            catch (Exception ex)
            {
                return new ResponseBaseModel<Res>
                {
                    Message = ex.Message,
                    StatusCode = HttpStatusCode.InternalServerError
                };
            }
        }

        public async Task<ResponseBaseModel<Res>> PostRequest<Req, Res>(
     string requestPath,
     Req req,
     bool isJwtRequired = true,
     bool isUpdateRequest = false)
        {
            try
            {
                var method = isUpdateRequest ? HttpMethod.Put : HttpMethod.Post;
                using var request = new HttpRequestMessage(method, requestPath)
                {
                    Content = JsonContent.Create(req)
                };

                var authError = await AttachAuthHeaderAsync<Res>(request, isJwtRequired);
                if (authError != null) return authError;

                using var response = await _httpClient.SendAsync(request);
                return await ParseResponse<Res>(response);
            }
            catch (Exception ex)
            {
                return new ResponseBaseModel<Res>
                {
                    Message = ex.Message,
                    StatusCode = HttpStatusCode.InternalServerError
                };
            }
        }

        private static async Task<ResponseBaseModel<Res>> ParseResponse<Res>(HttpResponseMessage response)
        {
            var data = await response.Content.ReadAsStringAsync();

            if (!string.IsNullOrWhiteSpace(data))
            {
                var parsed = JsonConvert.DeserializeObject<ResponseBaseModel<Res>>(data);
                if (parsed != null)
                {
                    return parsed;
                }
            }

            // Handles empty-body 401/403/500 responses from [Authorize] middleware without returning null
            return new ResponseBaseModel<Res>
            {
                StatusCode = response.StatusCode,
                Message = response.ReasonPhrase ?? response.StatusCode.ToString()
            };
        }
        private async Task<ResponseBaseModel<Res>?> AttachAuthHeaderAsync<Res>(
    HttpRequestMessage request,
    bool isJwtRequired)
        {
            if (!isJwtRequired) return null;

            var token = await _userSession.GetTokenAsync();
            if (string.IsNullOrWhiteSpace(token))
            {
                return new ResponseBaseModel<Res>
                {
                    StatusCode = HttpStatusCode.Unauthorized,
                    Message = "Authentication token is missing."
                };
            }

            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            return null;
        }
    }
}
using System.Net.Http.Headers;

namespace ElectionApp.Helpers
{
    public class HttpHelper
    {
        public HttpHelper()
        {

        }

        /// <summary>
        /// Always End with / 
        /// </summary>
        /// 
#if DEBUG
        public static string url = "https://localhost:7261/api/";
#else
        public static string url = "http://10.1.50.226/electionapp/api/";
#endif

        public static string _JwtToken;
        public static async Task<ResponseBaseModel<Res>> PostRequest<Req, Res>(IHttpClientFactory _httpFactory, string RequestPath, Req req, bool IsJwtRequired = true, bool isUpdateRequest = false)
        {
            try
            {
                var _httpClient = _httpFactory.CreateClient();
                _httpClient.BaseAddress = new Uri(url);

                if (IsJwtRequired)
                {
                    if (string.IsNullOrEmpty(_JwtToken))
                    {
                        return null;
                    }
                    else
                    {
                        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", HttpHelper._JwtToken);
                    }
                }

                HttpResponseMessage r = null;
                if (!isUpdateRequest)
                {
                    r = await _httpClient.PostAsJsonAsync<Req>(url + RequestPath, req);
                }
                else
                {
                    r = await _httpClient.PutAsJsonAsync<Req>(url + RequestPath, req);
                }

                var data = await r.Content.ReadAsStringAsync();
                var Response = Newtonsoft.Json.JsonConvert.DeserializeObject<ResponseBaseModel<Res>>(data);
                return Response;
            }
            catch (Exception e)
            {
                return new ResponseBaseModel<Res>() { Message = e.Message, StatusCode = System.Net.HttpStatusCode.InternalServerError };
            }



        }

        public static async Task<ResponseBaseModel<Res>> GetRequest<Res>(IHttpClientFactory _httpFactory, string RequestPath, bool IsJwtRequired = true)
        {
            try
            {
                var _httpClient = _httpFactory.CreateClient();
                _httpClient.BaseAddress = new Uri(url);
                if (IsJwtRequired)
                {
                    if (string.IsNullOrEmpty(_JwtToken))
                    {
                        return null;
                    }
                    //else
                    //{
                    //    _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", HttpHelper._JwtToken);
                    //}
                }
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _JwtToken);


                var r = await _httpClient.GetAsync(url + RequestPath);


                var data = await r.Content.ReadAsStringAsync();
                var Response = Newtonsoft.Json.JsonConvert.DeserializeObject<ResponseBaseModel<Res>>(data);
                return Response;


            }
            catch (Exception e)
            {

                return new ResponseBaseModel<Res>() { Message = e.Message, StatusCode = System.Net.HttpStatusCode.InternalServerError };
            }

        }
    }
    public class ResponseBaseModel<Res>
    {
        public Res ResponseObject { get; set; }
        public string Message { get; set; }
        public System.Net.HttpStatusCode StatusCode { get; set; }
    }
}

namespace ElectionApp.Helpers.Interfaces
{
    public interface IApiClient
    {
        Task<ResponseBaseModel<Res>> GetRequest<Res>(string requestPath, bool isJwtRequired = true);
        Task<ResponseBaseModel<Res>> PostRequest<Req, Res>(string requestPath, Req req, bool isJwtRequired = true, bool isUpdateRequest = false);
    }
}

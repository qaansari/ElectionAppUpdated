namespace ElectionApp.Helpers
{
    public class ResponseBaseModel<Res>
    {
        public Res ResponseObject { get; set; }
        public string Message { get; set; }
        public System.Net.HttpStatusCode StatusCode { get; set; }
    }
}

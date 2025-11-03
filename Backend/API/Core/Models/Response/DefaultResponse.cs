namespace Core.Models.Response
{
    public class DefaultResponse
    {
        public bool Status { get; set; }
        public string Message { get; set; }
        public dynamic Result { get; set; }
    }
}

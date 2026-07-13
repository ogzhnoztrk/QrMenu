namespace QM.WebDashboard.Models
{
    public class ErrorViewModel
    {
        public string? RequestId { get; set; }

        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
    public class ErrorModel
    {
        public ErrorModel(int _code, string _message)
        {
                code = _code;
            message = _message;
        }

        public int code { get; set; }
        public string message { get; set; }
    }
}

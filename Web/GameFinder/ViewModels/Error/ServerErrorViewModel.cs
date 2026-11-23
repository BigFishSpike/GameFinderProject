namespace GameFinder.ViewModels.Error
{
    public class ServerErrorViewModel
    {
        public string? RequestId { get; set; }

        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}

using Radzen;

namespace ElectionApp.Helpers
{
    public class NotificationHelper
    {
        private readonly NotificationService _nofificationService;
        public NotificationHelper(NotificationService nofificationService)
        {
            _nofificationService = nofificationService;
        }
        public void Message(NotificationSeverity type, string title, string desc)
        {
            var message = new NotificationMessage()
            {
                Severity = type,
                Summary = title,
                Detail = desc,
                Duration = 3000
            };
            _nofificationService.Notify(message);
        }
    }
}

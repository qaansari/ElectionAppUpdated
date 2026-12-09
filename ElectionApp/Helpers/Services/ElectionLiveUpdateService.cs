namespace ElectionApp.Helpers.Services
{
    public class ElectionLiveUpdateService
    {
        public event Func<int, Task>? OnResultsUpdated;

        public async Task NotifyResultsUpdatedAsync(int electionTemplateId)
        {
            if (OnResultsUpdated != null)
            {
                await OnResultsUpdated.Invoke(electionTemplateId);
            }
        }
    }
}
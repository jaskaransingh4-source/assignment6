namespace ExpenseTracker.Services;

public class PushNotificationService : INotificationService
{
    public Task SendAsync(string subject, string message)
    {
        File.AppendAllText("push.txt", $"{subject} - {message}\n");
        return Task.CompletedTask;
    }
}

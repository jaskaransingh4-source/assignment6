namespace ExpenseTracker.Services;

public interface INotificationService
{
    Task SendAsync(string subject, string message);
}

namespace CustomerService.Services
{
    public interface INotificationService
    {
        Task SendEmailAsync(string to, string subject, string body);
        Task SendInAppNotificationAsync(string userId, string message, string link = null);
        Task SendSmsAsync(string phoneNumber, string message);
    }
}

using TaskPlanner.Models;

namespace TaskPlanner.Services
{
    public interface INotificationService
    {
        System.Threading.Tasks.Task SendNotificationAsync(TaskItem task);
        System.Threading.Tasks.Task SendEmailNotificationAsync(string email, string subject, string message);
    }
}
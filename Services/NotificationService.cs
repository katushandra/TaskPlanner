using System.Net;
using System.Net.Mail;
using TaskPlanner.Models;

namespace TaskPlanner.Services
{
    public class NotificationService : INotificationService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<NotificationService> _logger;

        public NotificationService(IConfiguration configuration, ILogger<NotificationService> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        public async System.Threading.Tasks.Task SendNotificationAsync(TaskItem task)
        {
            try
            {
                // Здесь можно добавить браузерные уведомления
                _logger.LogInformation($"Уведомление: Задача '{task.Title}' должна быть выполнена до {task.DueDate}");

                task.NotificationSent = true;

                await System.Threading.Tasks.Task.CompletedTask;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Ошибка отправки уведомления: {ex.Message}");
            }
        }

        public async System.Threading.Tasks.Task SendEmailNotificationAsync(string email, string subject, string message)
        {
            try
            {
                var smtpServer = _configuration["NotificationSettings:SmtpServer"];
                var smtpPort = int.Parse(_configuration["NotificationSettings:SmtpPort"] ?? "587");
                var smtpUsername = _configuration["NotificationSettings:SmtpUsername"];
                var smtpPassword = _configuration["NotificationSettings:SmtpPassword"];

                if (string.IsNullOrEmpty(smtpServer) || string.IsNullOrEmpty(smtpUsername))
                {
                    _logger.LogWarning("SMTP настройки не настроены. Пропуск отправки email.");
                    return;
                }

                using (var client = new SmtpClient(smtpServer, smtpPort))
                {
                    client.Credentials = new NetworkCredential(smtpUsername, smtpPassword);
                    client.EnableSsl = true;

                    var mailMessage = new MailMessage
                    {
                        From = new MailAddress(smtpUsername),
                        Subject = subject,
                        Body = message,
                        IsBodyHtml = true
                    };
                    mailMessage.To.Add(email);

                    await client.SendMailAsync(mailMessage);
                }

                _logger.LogInformation($"Email уведомление отправлено на {email}");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Ошибка отправки email: {ex.Message}");
            }
        }
    }
}
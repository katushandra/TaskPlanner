using TaskPlanner.Models;

namespace TaskPlanner.Services
{
    public class NotificationBackgroundService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly IConfiguration _configuration;
        private readonly ILogger<NotificationBackgroundService> _logger;

        public NotificationBackgroundService(
            IServiceProvider serviceProvider,
            IConfiguration configuration,
            ILogger<NotificationBackgroundService> logger)
        {
            _serviceProvider = serviceProvider;
            _configuration = configuration;
            _logger = logger;
        }

        protected override async System.Threading.Tasks.Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using (var scope = _serviceProvider.CreateScope())
                    {
                        var taskService = scope.ServiceProvider.GetRequiredService<ITaskService>();
                        var notificationService = scope.ServiceProvider.GetRequiredService<INotificationService>();

                        var notificationTime = _configuration.GetValue<int>("NotificationSettings:NotificationTimeInMinutes", 30);
                        var from = DateTime.Now;
                        var to = DateTime.Now.AddMinutes(notificationTime);

                        var upcomingTasks = await taskService.GetUpcomingTasksAsync(from, to);

                        foreach (var task in upcomingTasks)
                        {
                            await notificationService.SendNotificationAsync(task);

                            await taskService.UpdateTaskAsync(task);

                            _logger.LogInformation($"Отправлено уведомление для задачи: {task.Title}");
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError($"Ошибка в фоновой службе уведомлений: {ex.Message}");
                }

                await System.Threading.Tasks.Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
            }
        }
    }
}
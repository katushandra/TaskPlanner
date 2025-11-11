using TaskPlanner.Models;

namespace TaskPlanner.Services
{
    public interface ITaskService
    {
        System.Threading.Tasks.Task<List<TaskItem>> GetAllTasksAsync(string sortBy = "CreatedDate");
        System.Threading.Tasks.Task<TaskItem?> GetTaskByIdAsync(int id);
        System.Threading.Tasks.Task CreateTaskAsync(TaskItem task);
        System.Threading.Tasks.Task UpdateTaskAsync(TaskItem task);
        System.Threading.Tasks.Task DeleteTaskAsync(int id);
        System.Threading.Tasks.Task MarkAsCompletedAsync(int id);
        System.Threading.Tasks.Task<List<TaskItem>> GetUpcomingTasksAsync(DateTime from, DateTime to);
    }
}
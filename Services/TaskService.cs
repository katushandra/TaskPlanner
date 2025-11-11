using Microsoft.EntityFrameworkCore;
using TaskPlanner.Data;
using TaskPlanner.Models;

namespace TaskPlanner.Services
{
    public class TaskService : ITaskService
    {
        private readonly ApplicationDbContext _context;

        public TaskService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async System.Threading.Tasks.Task<List<TaskItem>> GetAllTasksAsync(string sortBy = "CreatedDate")
        {
            var query = _context.Tasks.AsQueryable();

            query = sortBy switch
            {
                "DueDate" => query.OrderBy(t => t.DueDate),
                "DueDateDesc" => query.OrderByDescending(t => t.DueDate),
                "Title" => query.OrderBy(t => t.Title),
                "IsCompleted" => query.OrderBy(t => t.IsCompleted),
                _ => query.OrderByDescending(t => t.CreatedDate)
            };

            return await query.ToListAsync();
        }

        public async System.Threading.Tasks.Task<TaskItem?> GetTaskByIdAsync(int id)
        {
            return await _context.Tasks.FindAsync(id);
        }

        public async System.Threading.Tasks.Task CreateTaskAsync(TaskItem task)
        {
            task.CreatedDate = DateTime.Now;
            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();
        }

        public async System.Threading.Tasks.Task UpdateTaskAsync(TaskItem task)
        {
            _context.Tasks.Update(task);
            await _context.SaveChangesAsync();
        }

        public async System.Threading.Tasks.Task DeleteTaskAsync(int id)
        {
            var task = await GetTaskByIdAsync(id);
            if (task != null)
            {
                _context.Tasks.Remove(task);
                await _context.SaveChangesAsync();
            }
        }

        public async System.Threading.Tasks.Task MarkAsCompletedAsync(int id)
        {
            var task = await GetTaskByIdAsync(id);
            if (task != null)
            {
                task.IsCompleted = true;
                await UpdateTaskAsync(task);
            }
        }

        public async System.Threading.Tasks.Task<List<TaskItem>> GetUpcomingTasksAsync(DateTime from, DateTime to)
        {
            return await _context.Tasks
                .Where(t => !t.IsCompleted &&
                           !t.NotificationSent &&
                           t.DueDate >= from &&
                           t.DueDate <= to)
                .ToListAsync();
        }
    }
}
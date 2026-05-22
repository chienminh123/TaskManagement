using TaskManagement.DTOs;
using TaskManagement.Models;

namespace TaskManagement.Service
{
    public interface ITasksService
    {
        Task<IEnumerable<TaskItems>> GetAllTasksAsync();
        Task<TaskItems> CreateTaskAsync(CreateTaskRequest request);
        Task<TaskItems> CompleteTaskAsync(int id);
    }
}

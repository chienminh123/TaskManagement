using TaskManagement.DTOs;
using TaskManagement.Models;
using TaskManagement.Repositoties;

namespace TaskManagement.Service
{
    public class TasksService : ITasksService
    {
        private readonly ITaskRepository _repository;

        public TasksService(ITaskRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<TaskItems>> GetAllTasksAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<TaskItems> CreateTaskAsync(CreateTaskRequest request)
        {
            var newTask = new TaskItems(request.Title, request.Description);
            await _repository.AddAsync(newTask);
            return newTask;
        }

        public async Task<TaskItems> CompleteTaskAsync(int id)
        {
            var task = await _repository.GetByIdAsync(id);
            if (task == null)
                throw new Exception("Không tìm thấy công việc với ID này!");

            task.MarkAsCompleted();
            await _repository.UpdateAsync(task);

            return task;
        }
    }
}

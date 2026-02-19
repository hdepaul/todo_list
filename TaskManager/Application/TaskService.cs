using TaskManager.API.DTOs;

namespace TaskManager.Application
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _taskRepository;
        public TaskService(ITaskRepository taskRepository) 
        {
            _taskRepository = taskRepository;
        }

        public async Task<TaskDTO> AddAsync(CreateTaskDTO task)
        {
            var newtask = new Domain.Task()
            {
                Id = Guid.NewGuid(),
                Title = task.Title,
                IsCompleted = false,
                CreatedAt = DateTime.UtcNow
            };

            await _taskRepository.AddAsync(newtask);

            return new TaskDTO()
            {
                Id = newtask.Id,
                Title = task.Title,
                IsCompleted = newtask.IsCompleted,
                CreatedAt = DateTime.UtcNow
            }; 
        }

        public async Task Complete(Guid id)
        {
            var task = await _taskRepository.GetByIdAsync(id);
            if (task != null) 
                task.IsCompleted = true;

            await _taskRepository.SaveAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var task = await _taskRepository.GetByIdAsync(id);

            if (task != null)
            {
                await _taskRepository.DeleteAsync(task);
            }
        }

        public async Task<IEnumerable<TaskDTO>> GetAllAsync()
        {
            var tasks = await _taskRepository.GetAllAsync();

            return tasks.Select(x => new TaskDTO { Id = x.Id, Title = x.Title, IsCompleted = x.IsCompleted, CreatedAt = x.CreatedAt });
        }

        public async Task<TaskDTO?> GetByIdAsync(Guid id)
        {
            var task = await _taskRepository.GetByIdAsync(id);
            
            if (task == null)
                return null;

            return new TaskDTO()
            {
                Id = task.Id,
                Title = task.Title,
                IsCompleted = task.IsCompleted,
                CreatedAt = task.CreatedAt
            };
        }

        public async Task<IEnumerable<TaskDTO>> GetFilteredByStatus(bool complete)
        {
            var tasks = await _taskRepository.GetFilteredByStatus(complete);

            return tasks.Select(x => new TaskDTO { Id = x.Id, Title = x.Title, IsCompleted = x.IsCompleted, CreatedAt = x.CreatedAt });
        }

        public async Task<IEnumerable<TaskByUserDTO>> GetTaskByUser()
        {
            return await _taskRepository.GetTaskByUser();
        }
    }
}

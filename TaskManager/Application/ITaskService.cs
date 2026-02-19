using TaskManager.API.DTOs;

namespace TaskManager.Application
{

    public interface ITaskService 
    {
        Task Complete(Guid id);
        Task<IEnumerable<TaskDTO>> GetAllAsync();
        Task<TaskDTO?> GetByIdAsync(Guid id);
        Task<TaskDTO> AddAsync(CreateTaskDTO task);
        Task DeleteAsync(Guid id);

        Task<IEnumerable<TaskDTO>> GetFilteredByStatus(bool complete);
        Task<IEnumerable<TaskByUserDTO>> GetTaskByUser();
    }
}
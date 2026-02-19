using TaskManager.API.DTOs;

namespace TaskManager.Application
{
    public interface ITaskRepository
    {
        Task<IEnumerable<Domain.Task>> GetAllAsync();
        Task<Domain.Task?> GetByIdAsync(Guid id);
        Task AddAsync(Domain.Task task);
        Task DeleteAsync(Domain.Task task);
        Task SaveAsync();
        Task<IEnumerable<Domain.Task>> GetFilteredByStatus(bool complete);
        Task<IEnumerable<TaskByUserDTO>> GetTaskByUser();
    }
}

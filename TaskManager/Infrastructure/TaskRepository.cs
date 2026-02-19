using Microsoft.EntityFrameworkCore;
using TaskManager.API;
using TaskManager.API.DTOs;
using TaskManager.Application;

namespace TaskManager.Infrastructure
{

    public class TaskRepository : ITaskRepository
    {
        private readonly TaskDbContext _db;

        public TaskRepository(TaskDbContext db)
        {
              _db = db;
            
        }
        public async System.Threading.Tasks.Task AddAsync(Domain.Task task)
        {
      
            _db.Tasks.Add(task);
            await _db.SaveChangesAsync();
        }

        public async System.Threading.Tasks.Task DeleteAsync(Domain.Task task)
        {
           
                _db.Tasks.Remove(task);

                await _db.SaveChangesAsync();
                             
        }

        public async Task<IEnumerable<Domain.Task>> GetAllAsync()
        {
            return await _db.Tasks.ToListAsync();
        }

        public async Task<Domain.Task?> GetByIdAsync(Guid id)
        {
            return await _db.Tasks.FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<IEnumerable<Domain.Task>> GetFilteredByStatus(bool complete)
        {
            return await _db.Tasks.Where(t => t.IsCompleted == complete).ToListAsync();
        }

        public async Task<IEnumerable<TaskByUserDTO>> GetTaskByUser()
        {
            return await _db.Tasks
                            .Include(t => t.User)
                            .GroupBy(t => new { t.UserId, t.User!.Name })
                            .Select(g => new TaskByUserDTO()
                            {
                                UserId = g.Key.UserId,
                                UserName = g.Key.Name,
                                TotalTasks = g.Count(),
                                CompleteCount = g.Count(t => t.IsCompleted),
                            }).ToListAsync();

                            
                           
        }

        public async System.Threading.Tasks.Task SaveAsync()
        {
            await _db.SaveChangesAsync();
        }
    }
}

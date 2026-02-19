using Microsoft.EntityFrameworkCore;
using TaskManager.Domain;

namespace TaskManager.Infrastructure
{
    public class TaskDbContext: DbContext
    {
        public TaskDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Domain.Task> Tasks => Set<Domain.Task>();
        public DbSet<User> Users => Set<User>();
    }
}

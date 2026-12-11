using Microsoft.EntityFrameworkCore;
using ToDo.Models.Models;

namespace ToDo.Data.Context
{
    public class ToDoDbContext : DbContext
    {
        public ToDoDbContext(DbContextOptions<ToDoDbContext> context)
            : base(context)
        {
           
        }

        public DbSet<User> Users => Set<User>();
        public DbSet<ToDoItem> ToDoItems => Set<ToDoItem>();
        public DbSet<Step> Steps => Set<Step>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(
                typeof(ToDoDbContext).Assembly);
        }

    }
}

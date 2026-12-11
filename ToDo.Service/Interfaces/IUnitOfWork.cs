using ToDo.Models.Models;
using ToDo.Service.Interfaces.Repositories;

namespace ToDo.Service.Interfaces
{
    public interface IUnitOfWork
    {
        IGenericRepository<User> Users { get; }

        IGenericRepository<ToDoItem> ToDoItems { get; }

        IGenericRepository<Step> Steps { get; }

        Task<int> SaveChangesAsync();
    }
}

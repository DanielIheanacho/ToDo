using ToDo.Data.Context;
using ToDo.Models.Models;
using ToDo.Service.Interfaces;
using ToDo.Service.Interfaces.Repositories;

namespace ToDo.Data.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ToDoDbContext _context;
        private IGenericRepository<User>? _users;

        private IGenericRepository<ToDoItem>? _toDoItems;

        private IGenericRepository<Step>? _steps;

        public UnitOfWork(ToDoDbContext context)
        {
            _context = context;
        }


        public IGenericRepository<User> Users => _users ??= new GenericRepository<User>(_context);
        public IGenericRepository<ToDoItem> ToDoItems => _toDoItems ??= new GenericRepository<ToDoItem>(_context);
        public IGenericRepository<Step> Steps => _steps ??= new GenericRepository<Step>(_context);
        

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}

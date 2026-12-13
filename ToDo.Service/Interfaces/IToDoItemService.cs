using ToDo.Models.DTOs.ToDoItems;
using ToDo.Service.Results;

namespace ToDo.Service.Interfaces
{
    public interface IToDoItemService
    {
        Task<Result<ToDoItemResponseDto>> CreateAsync(
            CreateToDoItemDto createToDoItem,
            int userId);
        
    }
}

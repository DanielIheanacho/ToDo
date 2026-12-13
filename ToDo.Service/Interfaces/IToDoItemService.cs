using ToDo.Models.DTOs.ToDoItems;
using ToDo.Service.Results;

namespace ToDo.Service.Interfaces
{
    public interface IToDoItemService
    {
        Task<Result<ToDoItemResponseDto>> CreateAsync(
            CreateToDoItemDto createToDoItem,
            int userId);
        Task<Result<List<ToDoItemResponseDto>>> GetAllAsync(
            int userId);
        Task<Result<ToDoItemResponseDto>> GetByIdAsync(
            int toDoItemId, int userId);
        Task<Result<ToDoItemResponseDto>> UpdateAsync(
            int toDoItemId,
            int userId,
            UpdateToDoItemDto updateToDoItemDto);
        Task<Result<bool>> DeleteAsync(int toDoitemId, int userId);
    }
}

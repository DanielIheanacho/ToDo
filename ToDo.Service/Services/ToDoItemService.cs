using ToDo.Models.DTOs.ToDoItems;
using ToDo.Models.Models;
using ToDo.Service.Interfaces;
using ToDo.Service.Results;

namespace ToDo.Service.Services
{
    public class ToDoItemService : IToDoItemService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ToDoItemService(
            IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<ToDoItemResponseDto>> CreateAsync(
            CreateToDoItemDto createToDoItemDto,
            int userId)
        {
            var toDoItem = new ToDoItem
            {
                UserId = userId,
                Title = createToDoItemDto.Title.Trim(),
                DueDate = createToDoItemDto.DueDate,
                DueTime = createToDoItemDto.DueTime
            };

            _unitOfWork.ToDoItems.Add(toDoItem);

            await _unitOfWork.SaveChangesAsync();

            var response = new ToDoItemResponseDto
            {
                ToDoItemId = toDoItem.ToDoItemId,
                Title = toDoItem.Title,
                CompletedAt = toDoItem.CompletedAt,
                DueDate = toDoItem.DueDate,
                DueTime = toDoItem.DueTime
            };

            return Result<ToDoItemResponseDto>.Success(response);
        }

        public async Task<Result<List<ToDoItemResponseDto>>> GetAllAsync(
            int userId)
        {
            var itemList = await _unitOfWork.ToDoItems
                .FindAsync(u => u.UserId == userId);

            var itemListResponse = new List<ToDoItemResponseDto>();

            foreach (ToDoItem toDoItem in itemList)
            {
                itemListResponse.Add(
                    new ToDoItemResponseDto
                    {
                        ToDoItemId = toDoItem.ToDoItemId,
                        Title = toDoItem.Title,
                        CompletedAt = toDoItem.CompletedAt,
                        DueDate = toDoItem.DueDate,
                        DueTime = toDoItem.DueTime
                    });
            }

            return Result<List<ToDoItemResponseDto>>.Success(itemListResponse);
        }

        public async Task<Result<ToDoItemResponseDto>> GetByIdAsync(
           int toDoItemId,
           int userId)
        {
            var toDoItem = await _unitOfWork.ToDoItems.FirstOrDefaultAsync(
                t => t.ToDoItemId == toDoItemId && t.UserId == userId);

            if (toDoItem == null)
            {
                return Result<ToDoItemResponseDto>.Failure(
                    "Invalid Id",
                    "Can't get a ToDoItem with an invalid id");
            }

            var response = new ToDoItemResponseDto
            {
                ToDoItemId = toDoItem.ToDoItemId,
                Title = toDoItem.Title,
                CompletedAt = toDoItem.CompletedAt,
                DueDate = toDoItem.DueDate,
                DueTime = toDoItem.DueTime
            };
            return Result<ToDoItemResponseDto>.Success(response);
        }

        public async Task<Result<ToDoItemResponseDto>> UpdateAsync(
            int toDoItemId,
            int userId,
            UpdateToDoItemDto updateToDoItemDto)
        {
            var toDoItem = await _unitOfWork.ToDoItems.FirstOrDefaultAsync(
                t => t.ToDoItemId == toDoItemId && t.UserId == userId);

            if (toDoItem == null)
            {
                return Result<ToDoItemResponseDto>.Failure(
                    "Invalid Id",
                    "Can't Update a ToDoItem with an invalid id");
            }

            toDoItem.Title = updateToDoItemDto.Title.Trim();
            toDoItem.DueDate = updateToDoItemDto.DueDate;
            toDoItem.DueTime = updateToDoItemDto.DueTime;

            var response = new ToDoItemResponseDto
            {
                ToDoItemId = toDoItem.ToDoItemId,
                Title = toDoItem.Title,
                DueDate = toDoItem.DueDate,
                DueTime = toDoItem.DueTime
            };

            await _unitOfWork.SaveChangesAsync();

            return Result<ToDoItemResponseDto>.Success(response);
        }

        public async Task<Result<bool>> DeleteAsync(int toDoItemId, int userId)
        {
            var toDoItem = await _unitOfWork.ToDoItems
                .FirstOrDefaultAsync(
                t => t.ToDoItemId == toDoItemId && t.UserId == userId);

            if (toDoItem == null)
            {
                return Result<bool>.Failure(
                    "Invalid Id",
                    "Cannot delete a task with invalid Id");
            }

            _unitOfWork.ToDoItems.Delete(toDoItem);

            await _unitOfWork.SaveChangesAsync();

            return Result<bool>.Success(true);
        }
    }
}

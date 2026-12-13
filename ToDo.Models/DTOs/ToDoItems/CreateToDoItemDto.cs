using System.ComponentModel.DataAnnotations;

namespace ToDo.Models.DTOs.ToDoItems
{
    public record CreateToDoItemDto
    {
        [Required]
        [StringLength(200)]
        public string Title { get; init; } = string.Empty;
        public DateOnly? DueDate { get; init; }
        public TimeOnly? DueTime { get; init; }
    }
}

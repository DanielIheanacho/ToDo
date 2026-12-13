using System;
using System.Collections.Generic;
using System.Text;

namespace ToDo.Models.DTOs.ToDoItems
{
    public record ToDoItemResponseDto
    {
        public int ToDoItemId { get; init; }
        public string Title { get; init; } = string.Empty;
        public DateTime? CompletedAt { get; init; } 
        public DateOnly? DueDate { get; init; }
        public TimeOnly? DueTime { get; init; }
    }
}

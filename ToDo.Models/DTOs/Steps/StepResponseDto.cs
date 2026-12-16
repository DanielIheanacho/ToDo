namespace ToDo.Models.DTOs.Steps
{
    public record StepResponseDto
    {
        public int StepId { get; init; }
        public int ToDoItemId { get; init; }
        public string Title { get; init; } = string.Empty;
        public DateTime CreatedAt { get; init; }
    }
}

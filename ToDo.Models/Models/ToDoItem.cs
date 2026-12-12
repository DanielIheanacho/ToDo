namespace ToDo.Models.Models
{
    public class ToDoItem
    {
        public int ToDoItemId { get; set; }
        public int UserId { get; set; }
        public required string Title { get; set; }
        public DateTime? CompletedAt { get; set; }
        public DateOnly? DueDate { get; set; }
        public TimeOnly? DueTime { get; set; }

        public List<Step> Steps { get; set; } = [];
    }
}

namespace ToDo.Models
{
    public class Step
    {
        public int StepId { get; set; }
        public int ToDoItemId { get; set; }
        public required string Title { get; set; }
        public DateTime? CompletedAt { get; set; }
    }
}

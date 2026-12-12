namespace ToDo.Models.Models
{
    public class User
    {
        public int UserId { get; set; }
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required string Email { get; set; }
        public required string PasswordHash { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsProgrammer { get; set; }

        public List<ToDoItem> ToDoItems { get; set; } = [];
    }
}

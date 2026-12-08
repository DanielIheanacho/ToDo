namespace ToDo.Models.DTOs.Users
{
    public record RegisterUserResponseDto
    {
        public int UserId { get; init; }
        public string Email { get; init; } = string.Empty;
    }
}

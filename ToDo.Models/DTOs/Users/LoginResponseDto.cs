namespace ToDo.Models.DTOs.Users
{
    public record LoginResponseDto
    {
        public int UserId { get; init; }
        public string Email { get; init; } = string.Empty;
        public string FirstName { get; init; } = string.Empty;
        public string LastName { get; init; } = string.Empty;
        public string Token { get; init; } = string.Empty;
    }
}

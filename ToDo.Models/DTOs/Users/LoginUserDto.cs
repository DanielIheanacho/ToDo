using System.ComponentModel.DataAnnotations;

namespace ToDo.Models.DTOs.Users
{
    public record LoginUserDto
    {
        [Required]
        [EmailAddress]
        [StringLength(254)]
        public string Email { get; init; } = string.Empty;

        [Required]
        public string Password { get; init; } = string.Empty;
    }
}

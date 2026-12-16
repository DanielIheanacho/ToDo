using System.ComponentModel.DataAnnotations;

namespace ToDo.Models.DTOs.Steps
{
    public record CreateStepDto
    {
        [Required]
        [StringLength(200)]
        public string Title { get; init; } = string.Empty;
    }
}

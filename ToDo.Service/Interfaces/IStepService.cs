using ToDo.Models.DTOs.Steps;
using ToDo.Service.Results;

namespace ToDo.Service.Interfaces
{
    public interface IStepService
    {
        Task<Result<StepResponseDto>> CreateAsync(
            int taskId,
            int userId,
            CreateStepDto createStepDto);
    }
}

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
        Task<Result<List<StepResponseDto>>> GetAllAsync(
            int taskId,
            int userId);
        Task<Result<StepResponseDto>> GetByIdAsync(
            int stepId,
            int taskId,
            int userId);
        Task<Result<StepResponseDto>> UpdateAsync(
            int stepId,
            int taskId,
            int userId,
            UpdateStepDto updateStepDto);
        Task<Result<bool>> DeleteAsync(
            int stepId,
            int taskId,
            int userId);
    }
}

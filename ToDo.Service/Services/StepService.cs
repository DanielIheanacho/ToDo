using ToDo.Models.DTOs.Steps;
using ToDo.Models.Models;
using ToDo.Service.Interfaces;
using ToDo.Service.Results;

namespace ToDo.Service.Services
{
    public class StepService : IStepService
    {
        private readonly IUnitOfWork _unitOfWork;

        public StepService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<StepResponseDto>> CreateAsync(
            int taskId,
            int userId,
            CreateStepDto createStepDto)
        {
            var task = await _unitOfWork.ToDoItems.FirstOrDefaultAsync(
                t => t.ToDoItemId == taskId && t.UserId == userId);

            if (task == null)
            {
                return Result<StepResponseDto>.Failure(
                    "Invalid Task",
                    "The specified task does not exist or you do not have permission to access it.");
            }

            var step = new Step
            {
                ToDoItemId = task.ToDoItemId,
                Title = createStepDto.Title.Trim()
            };

            task.Steps.Add(step);

            _unitOfWork.Steps.Add(step);
             
            await _unitOfWork.SaveChangesAsync();

            var stepResponse = new StepResponseDto
            {
                StepId = step.StepId,
                ToDoItemId = step.ToDoItemId,
                Title = step.Title
            };

            return Result<StepResponseDto>.Success(stepResponse);
        }

    }
}

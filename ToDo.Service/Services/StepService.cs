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

        public async Task<Result<List<StepResponseDto>>> GetAllAsync(
        int taskId,
        int userId)
        {
           var task = await _unitOfWork.ToDoItems.FirstOrDefaultAsync(
                t => t.ToDoItemId == taskId && t.UserId == userId);

            if (task == null)
            {
                return Result<List<StepResponseDto>>.Failure(
                    "Invalid Task",
                    "The specified task does not exist or you do not have permission to access it.");
            }

            var steps = await _unitOfWork.Steps.FindAsync(
                s => s.ToDoItemId == task.ToDoItemId);

            var stepResponses = steps.Select(step => new StepResponseDto
            {
                StepId = step.StepId,
                ToDoItemId = step.ToDoItemId,
                Title = step.Title
            }).ToList();

            return Result<List<StepResponseDto>>.Success(stepResponses);
        }

        public async Task<Result<StepResponseDto>> GetByIdAsync(
        int taskId,
        int stepId,
        int userId)
        {
            var task = await _unitOfWork.ToDoItems.FirstOrDefaultAsync(
                t => t.ToDoItemId == taskId && t.UserId == userId);

            if (task == null)
            {
                return Result<StepResponseDto>.Failure(
                    "Invalid Task",
                    "The specified task does not exist or you do not have permission to access it.");
            }

            var step = await _unitOfWork.Steps.FirstOrDefaultAsync(
                s => s.StepId == stepId && s.ToDoItemId == task.ToDoItemId);

            if (step == null)
            {
                return Result<StepResponseDto>.Failure(
                    "Invalid Step",
                    "The specified step does not exist within this task.");
            }

            var stepResponse = new StepResponseDto
            {
                StepId = step.StepId,
                ToDoItemId = step.ToDoItemId,
                Title = step.Title
            };

            return Result<StepResponseDto>.Success(stepResponse);
        }

        public async Task<Result<StepResponseDto>> UpdateAsync(
        int taskId,
        int stepId,
        int userId,
        UpdateStepDto updateStepDto)
        {
            var task = await _unitOfWork.ToDoItems.FirstOrDefaultAsync(
                t => t.ToDoItemId == taskId && t.UserId == userId);

            if (task == null)
            {
                return Result<StepResponseDto>.Failure(
                    "Invalid Task",
                    "The specified task does not exist or you do not have permission to access it.");
            }

            var step = await _unitOfWork.Steps.FirstOrDefaultAsync(
                s => s.StepId == stepId && s.ToDoItemId == task.ToDoItemId);

            if (step == null)
            {
                return Result<StepResponseDto>.Failure(
                    "Invalid Step",
                    "The specified step does not exist within this task.");
            }

            if (string.IsNullOrWhiteSpace(updateStepDto.Title))
            {
                return Result<StepResponseDto>.Failure(
                    "Invalid Title",
                    "Step title cannot be empty.");
            }

            step.Title = updateStepDto.Title.Trim();

            await _unitOfWork.SaveChangesAsync();

            var stepResponse = new StepResponseDto
            {
                StepId = step.StepId,
                ToDoItemId = step.ToDoItemId,
                Title = step.Title
            };

            return Result<StepResponseDto>.Success(stepResponse);
        }

        public async Task<Result<bool>> DeleteAsync(
        int taskId,
        int stepId,
        int userId)
        {
            var task = await _unitOfWork.ToDoItems.FirstOrDefaultAsync(
                t => t.ToDoItemId == taskId && t.UserId == userId);

            if (task == null)
            {
                return Result<bool>.Failure(
                    "Invalid Task",
                    "The specified task does not exist or you do not have permission to access it.");
            }

            var step = await _unitOfWork.Steps.FirstOrDefaultAsync(
                s => s.StepId == stepId && s.ToDoItemId == task.ToDoItemId);

            if (step == null)
            {
                return Result<bool>.Failure(
                    "Invalid Step",
                    "The specified step does not exist within this task.");
            }

            _unitOfWork.Steps.Delete(step);

            await _unitOfWork.SaveChangesAsync();

            return Result<bool>.Success(true);
        }
    }
}

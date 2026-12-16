using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using ToDo.Models.DTOs.Steps;
using ToDo.Service.Interfaces;

namespace ToDo.Api.Controllers
{
    [ApiController]
    [Route("api/todoitem/{taskId:int}/steps")]
    [Authorize]
    public class StepController : ControllerBase
    {
        private readonly IStepService _stepService;

        public StepController(IStepService stepService)
        {
            _stepService = stepService;
        }

        // POST: api/todoitem/{taskId}/steps
        [HttpPost]
        public async Task<IActionResult> CreateAsync(
            int taskId,
            [FromBody] CreateStepDto createStepDto)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(userIdClaim, out int userId))
            {
                return Unauthorized();
            }

            var result = await _stepService.CreateAsync(
                taskId,
                userId,
                createStepDto);

            if (!result.IsSuccess)
            {
                return NotFound(new
                {
                    result.ErrorCode,
                    result.ErrorMessage
                });
            }

            return StatusCode(StatusCodes.Status201Created, result.Value);
        }

        // GET: api/todoitem/{taskId}/steps
        [HttpGet]
        public async Task<IActionResult> GetAllAsync(int taskId)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(userIdClaim, out int userId))
            {
                return Unauthorized();
            }

            var result = await _stepService.GetAllAsync(taskId, userId);

            if (!result.IsSuccess)
            {
                return NotFound(new
                {
                    result.ErrorCode,
                    result.ErrorMessage
                });
            }

            return Ok(result.Value);
        }

        // GET: api/todoitem/{taskId}/steps/{stepId}
        [HttpGet("{stepId:int}")]
        public async Task<IActionResult> GetByIdAsync(
            int taskId,
            int stepId)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(userIdClaim, out int userId))
            {
                return Unauthorized();
            }

            var result = await _stepService.GetByIdAsync(
                taskId,
                stepId,
                userId);

            if (!result.IsSuccess)
            {
                return NotFound(new
                {
                    result.ErrorCode,
                    result.ErrorMessage
                });
            }

            return Ok(result.Value);
        }

        // PUT: api/todoitem/{taskId}/steps/{stepId}
        [HttpPut("{stepId:int}")]
        public async Task<IActionResult> UpdateAsync(
            int taskId,
            int stepId,
            [FromBody] UpdateStepDto updateStepDto)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(userIdClaim, out int userId))
            {
                return Unauthorized();
            }

            var result = await _stepService.UpdateAsync(
                taskId,
                stepId,
                userId,
                updateStepDto);

            if (!result.IsSuccess)
            {
                return NotFound(new
                {
                    result.ErrorCode,
                    result.ErrorMessage
                });
            }

            return Ok(result.Value);
        }

        // DELETE: api/todoitem/{taskId}/steps/{stepId}
        [HttpDelete("{stepId:int}")]
        public async Task<IActionResult> DeleteAsync(
            int taskId,
            int stepId)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(userIdClaim, out int userId))
            {
                return Unauthorized();
            }

            var result = await _stepService.DeleteAsync(
                taskId,
                stepId,
                userId);

            if (!result.IsSuccess)
            {
                return NotFound(new
                {
                    result.ErrorCode,
                    result.ErrorMessage
                });
            }

            return NoContent();
        }
    }
}
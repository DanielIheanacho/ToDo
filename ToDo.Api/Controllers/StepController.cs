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
    }
}
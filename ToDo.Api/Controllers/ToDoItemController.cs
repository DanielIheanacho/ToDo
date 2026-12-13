using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using ToDo.Models.DTOs.ToDoItems;
using ToDo.Service.Interfaces;

namespace ToDo.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ToDoItemController : ControllerBase
    {
        private readonly IToDoItemService _toDoItemService;

        public ToDoItemController(IToDoItemService toDoItemService)
        {
            _toDoItemService = toDoItemService;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateToDoItemDto createToDoItemDto)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if(!int.TryParse(userIdClaim, out int userId))
            {
                return Unauthorized();
            }

            var result = await _toDoItemService.CreateAsync(createToDoItemDto, userId);

            return StatusCode(StatusCodes.Status201Created, result.Value);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdClaim, out int userId))
            {
                return Unauthorized();
            }

            var result = await _toDoItemService.GetAllAsync(userId);

            return Ok(result.Value);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(userIdClaim, out int userId))
            {
                return Unauthorized();
            }

            var result = await _toDoItemService.GetByIdAsync(
                id,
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

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateAsync(
            int id,
            [FromBody] UpdateToDoItemDto updateToDoItemDto)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(userIdClaim, out int userId))
            {
                return Unauthorized();
            }

            var result = await _toDoItemService.UpdateAsync(
                id,
                userId,
                updateToDoItemDto);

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

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(userIdClaim, out int userId))
            {
                return Unauthorized();
            }

            var result = await _toDoItemService.DeleteAsync(id, userId);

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

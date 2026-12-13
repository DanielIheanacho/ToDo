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
    }
}

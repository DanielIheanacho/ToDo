using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ToDo.Models.DTOs.Users;
using ToDo.Service.Interfaces;

namespace ToDo.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IAuthenticationService _authenticationService;

        public UserController(
            IUserService userService,
            IAuthenticationService authenticationService)
        {
            _userService = userService;
            _authenticationService = authenticationService;
        }

        [HttpPost("register")]
        public async Task<ActionResult> Register(
            [FromBody] RegisterUserDto registerUserDto)
        {
            var result = await _userService.RegisterAsync(registerUserDto);

            if(!result.IsSuccess)
            {
                return Conflict(new
                {
                    result.ErrorCode,
                    result.ErrorMessage
                });
            }

            return StatusCode(
                StatusCodes.Status201Created,
                result.Value);
        }
    }
}

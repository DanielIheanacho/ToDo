
using Microsoft.AspNetCore.Mvc;
using ToDo.Models.DTOs.Users;
using ToDo.Service.Interfaces;

namespace ToDo.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthenticationController : ControllerBase
    {
        private readonly IAuthenticationService _authenticationService;

        public AuthenticationController(IAuthenticationService authenticationService)
        {
            _authenticationService = authenticationService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(
            [FromBody] LoginUserDto loginUserDto)
        {
            var result = await _authenticationService.LoginAsync(loginUserDto);

            if( ! result.IsSuccess)
            {
                return Unauthorized(new
                {
                    result.ErrorCode,
                    result.ErrorMessage
                });
            }

            return Ok(result.Value);
        }
    }
}

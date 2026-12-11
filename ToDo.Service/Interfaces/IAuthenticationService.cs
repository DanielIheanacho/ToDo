using ToDo.Models.DTOs.Users;
using ToDo.Service.Results;

namespace ToDo.Service.Interfaces
{
    public interface IAuthenticationService
    {
        Task<Result<LoginResponseDto>> LoginAsync(LoginUserDto loginUserDto);
    }
}

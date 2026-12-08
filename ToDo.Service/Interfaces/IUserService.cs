using ToDo.Models.DTOs.Users;
using ToDo.Service.Results;

namespace ToDo.Service.Interfaces
{
    public interface IUserService
    {
        Task<Result<RegisterUserResponseDto>> RegisterAsync(
           RegisterUserDto registerUserDto);
    }
}

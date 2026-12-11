using ToDo.Models.Models;

namespace ToDo.Service.Interfaces
{
    public interface IJwtTokenService
    {
        public string GenerateToken(User user);
    }
}

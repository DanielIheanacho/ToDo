using Microsoft.AspNetCore.Identity;
using ToDo.Models.DTOs.Users;
using ToDo.Models.Models;
using ToDo.Service.Constants;
using ToDo.Service.Interfaces;
using ToDo.Service.Results;

namespace ToDo.Service.Services
{
    public class UserService : IUserService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPasswordHasher<User> _passwordHasher;

        public UserService(
            IUnitOfWork unitOfWork,
            IPasswordHasher<User> passwordHasher)
        {
            _unitOfWork = unitOfWork;
            _passwordHasher = passwordHasher;
        }

        public async Task<Result<RegisterUserResponseDto>> RegisterAsync(
            RegisterUserDto registerUserDto)
        {
            var normalizedEmail = registerUserDto.Email.Trim().ToLowerInvariant();

            var emailExists = await _unitOfWork.Users.ExistsAsync(user => user.Email == normalizedEmail);

            if (emailExists)
            {
                return Result<RegisterUserResponseDto>.Failure(
                    ErrorCodes.Users.DuplicateEmail,
                    "This email address is already registered.");
            }

            var user = new User
            {
                FirstName = registerUserDto.FirstName.Trim(),
                LastName = registerUserDto.LastName.Trim(),
                Email = normalizedEmail,
                PasswordHash = string.Empty
            };

            user.PasswordHash = _passwordHasher.HashPassword(
                user,
                registerUserDto.Password);

            _unitOfWork.Users.Add(user);
            await _unitOfWork.SaveChangesAsync();

            var response = new RegisterUserResponseDto
            {
                UserId = user.UserId,
                Email = user.Email
            };

            return Result<RegisterUserResponseDto>.Success(response);
        }


    }
}

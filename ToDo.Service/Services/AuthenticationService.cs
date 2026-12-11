using Microsoft.AspNetCore.Identity;
using ToDo.Models.DTOs.Users;
using ToDo.Models.Models;
using ToDo.Service.Interfaces;
using ToDo.Service.Results;

namespace ToDo.Service.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPasswordHasher<User> _passwordHasher;
        private readonly IJwtTokenService _jwtTokenService;

        public AuthenticationService(
            IUnitOfWork unitOfWork,
            IPasswordHasher<User> passwordHasher,
            IJwtTokenService jwtTokenService)
        {
            _unitOfWork = unitOfWork;
            _passwordHasher = passwordHasher;
            _jwtTokenService = jwtTokenService;
        }

        public async Task<Result<LoginResponseDto>> LoginAsync(LoginUserDto loginUserDto)
        {
            var normalizedEmail = loginUserDto.Email.Trim().ToLowerInvariant();

            var user = await _unitOfWork.Users.FirstOrDefaultAsync(
                u => u.Email == normalizedEmail);

            if(user == null || !user.IsActive)
            {
                return Result<LoginResponseDto>.Failure(
                    "Authentication.InvalidCredentials",
                    "Invalid email or password.");
            }

            var verificationResult = _passwordHasher.VerifyHashedPassword(
                user,
                user.PasswordHash,
                loginUserDto.Password);

            if (verificationResult == PasswordVerificationResult.Failed)
            {
                return Result<LoginResponseDto>.Failure(
                    "Authentication.InvalidCredentials",
                    "Invalid email or password.");
            }
           
            if (verificationResult == PasswordVerificationResult.SuccessRehashNeeded)
            {
                var newPasswordHash = _passwordHasher.HashPassword(user, loginUserDto.Password);

                user.PasswordHash = newPasswordHash;

                _unitOfWork.Users.Update(user);
                await _unitOfWork.SaveChangesAsync();
            }

            var token = _jwtTokenService.GenerateToken(user);

            var loginResponseDto = new LoginResponseDto
            {
                UserId = user.UserId,
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Token = token
            };

            return Result<LoginResponseDto>.Success(loginResponseDto);     
        }
    }
}

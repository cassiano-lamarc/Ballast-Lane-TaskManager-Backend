using TaskManager.Domain.DTO;
using TaskManager.Domain.DTO.Requests;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Interfaces;

namespace TaskManager.Application.Services
{
    public class LoginService : ILoginService
    {
        private readonly IAuthService _authService;
        private readonly IUserRepository _userRepository;

        public LoginService(IAuthService authService, IUserRepository userRepository)
        {
            _authService = authService;
            _userRepository = userRepository;
        }

        public async Task<UserLoginDto> Login(LoginRequest req)
        {
            if (string.IsNullOrWhiteSpace(req.Email) || string.IsNullOrWhiteSpace(req.Password))
                throw new Exception("Email and password are required");

            User? user = await _userRepository.GetByEmailAsync(req.Email.Trim().ToLowerInvariant());
            if (user  == null)
                throw new Exception("Invalid credentials");

            if (!BCrypt.Net.BCrypt.Verify(req.Password, user?.PasswordHash))
                throw new Exception("Invalid credentials");

            var token = _authService.GenerateToken(user!);
            return new UserLoginDto() { Id = user!.Id, Email = user.Email, Name = user.Name, Token = token };
        }
    }
}

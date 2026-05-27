using TaskManager.Domain.DTO;
using TaskManager.Domain.DTO.Requests;

namespace TaskManager.Domain.Interfaces;

public interface ILoginService
{
    Task<UserLoginDto> Login(LoginRequest req);
}

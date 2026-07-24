using DomMoveisApp.Aplication.DTOs;
using DomMoveisApp.Application.DTOs;

namespace DomMoveisApp.Application.Services.Interfaces;

public interface IAuthService
{
    Task<LoginResponseDto> LoginAsync(string email, string senha);
    Task<bool> RefreshTokenAsync();
    Task<bool> LogoutAsync();
    bool IsAuthenticated { get; }
    UserDto? CurrentUser { get; }
}
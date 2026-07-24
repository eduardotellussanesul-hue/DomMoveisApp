using DomMoveisApp.Aplication.DTOs;
using DomMoveisApp.Application.DTOs;

namespace DomMoveisApp.Application.Services.Interfaces;

public interface IUserService
{
    Task<UserDto?> GetCurrentUserAsync();
    Task<UserDto?> GetUserByIdAsync(string id);
    Task<IEnumerable<UserDto>> GetAllUsersAsync(int page = 1, int limit = 10);
    Task<bool> UpdateUserAsync(string id, UserDto userDto);
    Task<bool> UpdatePasswordAsync(string id, string senhaAtual, string novaSenha);
    Task<bool> DeleteUserAsync(string id);
}
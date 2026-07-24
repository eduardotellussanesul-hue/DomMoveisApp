using DomMoveisApp.Aplication.DTOs;
using DomMoveisApp.Application.DTOs;
using DomMoveisApp.Application.Services.Interfaces;
using DomMoveisApp.Infrastructure.Networking;

namespace DomMoveisApp.Application.Services.Implementations;

public class UserService : IUserService
{
    private readonly ApiClient _apiClient;

    public UserService(ApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<UserDto?> GetCurrentUserAsync()
    {
        var response = await _apiClient.GetAsync<ApiResponse<UserDto>>("user/me");
        return response?.Data;
    }

    public async Task<UserDto?> GetUserByIdAsync(string id)
    {
        var response = await _apiClient.GetAsync<ApiResponse<UserDto>>($"user/{id}");
        return response?.Data;
    }
    public async Task<IEnumerable<UserDto>> GetAllUsersAsync(int page = 1, int limit = 10)
    {
        var response = await _apiClient.GetAsync<ApiResponse<IEnumerable<UserDto>>>($"user?page={page}&limit={limit}");
        return response?.Data ?? new List<UserDto>();
    }

    public async Task<bool> UpdateUserAsync(string id, UserDto userDto)
    {
        var response = await _apiClient.PutAsync<ApiResponse<dynamic>>($"user/{id}", userDto);
        return response?.Success ?? false;
    }

    public async Task<bool> UpdatePasswordAsync(string id, string senhaAtual, string novaSenha)
    {
        var request = new { senhaAtual, novaSenha };
        var response = await _apiClient.PutAsync<ApiResponse<dynamic>>($"user/{id}/password", request);
        return response?.Success ?? false;
    }

    public async Task<bool> DeleteUserAsync(string id)
    {
        var response = await _apiClient.DeleteAsync<ApiResponse<dynamic>>($"user/{id}");
        return response?.Success ?? false;
    }
}
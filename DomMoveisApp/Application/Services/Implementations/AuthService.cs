using System.Net.Http.Json;
using DomMoveisApp.Application.DTOs;
using DomMoveisApp.Application.Services.Interfaces;
using DomMoveisApp.Infrastructure.Networking;
using DomMoveisApp.Aplication.DTOs;
using DomMoveisApp.Shared.Constants; 

namespace DomMoveisApp.Application.Services.Implementations;

public class AuthService : IAuthService
{
    private readonly ApiClient _apiClient;
    private readonly TokenManager _tokenManager;

    public AuthService(ApiClient apiClient, TokenManager tokenManager)
    {
        _apiClient = apiClient;
        _tokenManager = tokenManager;
    }

    public bool IsAuthenticated => !string.IsNullOrEmpty(_tokenManager.AccessToken);
    public UserDto? CurrentUser { get; private set; }

    public async Task<LoginResponseDto> LoginAsync(string email, string senha)
    {
        try
        {
            var request = BuildLoginRequest(email, senha);
            var response = await _apiClient.PostAsync<LoginResponseDto>("auth/login", request);

            return HandleLoginResponse(response);
        }
        catch (Exception ex)
        {
            return CreateErrorResponse(ex.Message);
        }
    }

    public async Task<bool> RefreshTokenAsync()
    {
        try
        {
            var refreshToken = _tokenManager.RefreshToken;
            if (string.IsNullOrEmpty(refreshToken))
                return false;

            var response = await _apiClient.PostAsync<dynamic>("auth/refresh-token", new { refreshToken });

            return HandleRefreshTokenResponse(response);
        }
        catch
        {
            return false;
        }
    }

    public async Task<bool> LogoutAsync()
    {
        try
        {
            await PerformLogout();
            ClearSession();
            return true;
        }
        catch
        {
            return false;
        }
    }

    private static LoginRequestDto BuildLoginRequest(string email, string senha)
        => new LoginRequestDto { Email = email, Senha = senha };

    private void StoreTokens(string accessToken, string refreshToken)
    {
        _tokenManager.AccessToken = accessToken;
        _tokenManager.RefreshToken = refreshToken;
    }

    private LoginResponseDto HandleLoginResponse(LoginResponseDto? response)
    {
        if (response == null)
            return CreateErrorResponse(ErrorMessages.DefaultLoginError);

        if (IsLoginSuccessful(response))
        {
            var tokens = response.Data!.Tokens!;
            StoreTokens(tokens.AccessToken!, tokens.RefreshToken!);
            CurrentUser = response.Data.User!;
            return response;
        }

        return CreateErrorResponse(response.Message ?? ErrorMessages.DefaultLoginError);
    }

    private static bool IsLoginSuccessful(LoginResponseDto response)
        => response.Success &&
           response.Data?.Tokens != null &&
           !string.IsNullOrEmpty(response.Data.Tokens.AccessToken) &&
           !string.IsNullOrEmpty(response.Data.Tokens.RefreshToken);

    private bool HandleRefreshTokenResponse(dynamic? response)
    {
        if (response?.Success != true)
            return false;

        var newAccessToken = response.Data?.accessToken?.ToString();
        if (string.IsNullOrEmpty(newAccessToken))
            return false;

        _tokenManager.AccessToken = newAccessToken!;
        return true;
    }

    private async Task PerformLogout()
    {
        if (!string.IsNullOrEmpty(CurrentUser?.Id))
        {
            await _apiClient.PostAsync<dynamic>($"auth/logout/{CurrentUser.Id}", new { });
        }
    }

    private void ClearSession()
    {
        _tokenManager.ClearTokens();
        CurrentUser = null;
    }

    private static LoginResponseDto CreateErrorResponse(string message)
        => new LoginResponseDto { Success = false, Message = message };
}
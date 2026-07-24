using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using DomMoveisApp.Application.DTOs;

namespace DomMoveisApp.Infrastructure.Networking;

public class ApiClient
{
    private readonly HttpClient _httpClient;
    private readonly TokenManager _tokenManager;
    private readonly JsonSerializerOptions _jsonOptions;

    private const string JsonMediaType = "application/json";

    public ApiClient(HttpClient httpClient, TokenManager tokenManager)
    {
        _httpClient = httpClient;
        _tokenManager = tokenManager;
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };
    }
    public async Task<T?> GetAsync<T>(string endpoint)
        where T : class
    {
        using var request = BuildRequest(HttpMethod.Get, endpoint);
        using var response = await SendRequestAsync(request);
        return await HandleResponseAsync<T>(response);
    }

    public async Task<T?> PostAsync<T>(string endpoint, object? data = null)
        where T : class
    {
        using var request = BuildRequest(HttpMethod.Post, endpoint, data);
        using var response = await SendRequestAsync(request);
        return await HandleResponseAsync<T>(response);
    }

    public async Task<T?> PutAsync<T>(string endpoint, object? data = null)
        where T : class
    {
        using var request = BuildRequest(HttpMethod.Put, endpoint, data);
        using var response = await SendRequestAsync(request);
        return await HandleResponseAsync<T>(response);
    }

    public async Task<T?> DeleteAsync<T>(string endpoint)
        where T : class
    {
        using var request = BuildRequest(HttpMethod.Delete, endpoint);
        using var response = await SendRequestAsync(request);
        return await HandleResponseAsync<T>(response);
    }

    private HttpRequestMessage BuildRequest(HttpMethod method, string endpoint, object? data = null)
    {
        var request = new HttpRequestMessage(method, endpoint);

        if (!string.IsNullOrEmpty(_tokenManager.AccessToken))
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _tokenManager.AccessToken);
        }

        if (data != null && (method == HttpMethod.Post || method == HttpMethod.Put))
        {
            var json = JsonSerializer.Serialize(data);
            request.Content = new StringContent(json, Encoding.UTF8, JsonMediaType);
        }

        return request;
    }

    private async Task<HttpResponseMessage> SendRequestAsync(HttpRequestMessage request)
    {
        try
        {
            return await _httpClient.SendAsync(request);
        }
        catch (HttpRequestException ex)
        {
            throw new Exception("Erro de rede. Verifique sua conexão.", ex);
        }
    }

    private async Task<T?> HandleResponseAsync<T>(HttpResponseMessage response)
        where T : class
    {
        if (response.IsSuccessStatusCode)
        {
            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<T>(content, _jsonOptions);
        }

        if (response.StatusCode == HttpStatusCode.Unauthorized)
        {
            if (await RefreshTokenAsync())
            {
                throw new UnauthorizedAccessException("Token renovado, tente novamente.");
            }
            throw new UnauthorizedAccessException("Sessão expirada. Faça login novamente.");
        }

        var errorContent = await response.Content.ReadAsStringAsync();
        var errorResponse = JsonSerializer.Deserialize<ApiResponse<object>>(errorContent, _jsonOptions);
        throw new Exception(errorResponse?.Message ?? $"Erro {response.StatusCode}: {response.ReasonPhrase}");
    }

    private async Task<bool> RefreshTokenAsync()
    {
        var refreshToken = _tokenManager.RefreshToken;
        if (string.IsNullOrEmpty(refreshToken))
            return false;

        try
        {
            var request = new HttpRequestMessage(HttpMethod.Post, "auth/refresh-token");
            var payload = new { refreshToken };
            var json = JsonSerializer.Serialize(payload);
            request.Content = new StringContent(json, Encoding.UTF8, JsonMediaType);

            using var response = await _httpClient.SendAsync(request);
            if (!response.IsSuccessStatusCode)
                return false;

            var content = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(content);
            var root = doc.RootElement;
            if (!root.TryGetProperty("success", out var success) || !success.GetBoolean())
                return false;

            var data = root.GetProperty("data");
            if (!data.TryGetProperty("accessToken", out var tokenProp))
                return false;

            var newAccessToken = tokenProp.GetString();
            if (string.IsNullOrEmpty(newAccessToken))
                return false;

            _tokenManager.AccessToken = newAccessToken;
            return true;
        }
        catch
        {
            return false;
        }
    }
}
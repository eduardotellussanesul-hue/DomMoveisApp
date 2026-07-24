using System.Text.Json;
using Microsoft.Maui.Storage;

namespace DomMoveisApp.Infrastructure.Networking;

public class TokenManager
{
    private const string AccessTokenKey = "access_token";
    private const string RefreshTokenKey = "refresh_token";

    public string AccessToken
    {
        get => Preferences.Get(AccessTokenKey, string.Empty);
        set => Preferences.Set(AccessTokenKey, value);
    }

    public string RefreshToken
    {
        get => Preferences.Get(RefreshTokenKey, string.Empty);
        set => Preferences.Set(RefreshTokenKey, value);
    }

    public void ClearTokens()
    {
        Preferences.Remove(AccessTokenKey);
        Preferences.Remove(RefreshTokenKey);
    }

    public bool HasTokens => !string.IsNullOrEmpty(AccessToken) && !string.IsNullOrEmpty(RefreshToken);
}
namespace DomMoveisApp.Infrastructure.Networking;

public static class ApiEndpoints
{
    private const string BaseUrl = "https://dommoveis.store/api";

    // Auth – endpoints fixos (sem parâmetros)
    public static string Login => $"{BaseUrl}/auth/login";
    public static string RefreshToken => $"{BaseUrl}/auth/refresh-token";
    public static string Register => $"{BaseUrl}/auth/register";

    // Auth – endpoints com parâmetros (usamos métodos)
    public static string Logout(string userId) => $"{BaseUrl}/auth/logout/{userId}";

    // User – fixos
    public static string Me => $"{BaseUrl}/user/me";
    public static string Users => $"{BaseUrl}/user";
    public static string UserCount => $"{BaseUrl}/user/count";

    // User – com parâmetros (métodos)
    public static string UserById(string id) => $"{BaseUrl}/user/{id}";
    public static string UserByEmail(string email) => $"{BaseUrl}/user/email/{email}";
    public static string UserByRole(int role) => $"{BaseUrl}/user/role/{role}";
    public static string UserByStatus(string status) => $"{BaseUrl}/user/status/{status}";
    public static string UserPassword(string id) => $"{BaseUrl}/user/{id}/password";
    public static string UserLastAccess(string id) => $"{BaseUrl}/user/{id}/last-access";
    public static string UserReactivate(string id) => $"{BaseUrl}/user/{id}/reactivate";
    public static string UserPermanentDelete(string id) => $"{BaseUrl}/user/{id}/permanent";
}
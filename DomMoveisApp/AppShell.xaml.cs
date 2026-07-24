using DomMoveisApp.Application.Services.Interfaces;
using DomMoveisApp.Infrastructure.Networking;

namespace DomMoveisApp;

public partial class AppShell : Shell
{
    private readonly IAuthService _authService;

    public AppShell(IAuthService authService)
    {
        InitializeComponent();
        _authService = authService;

        if (_authService.IsAuthenticated)
        {
            GoToAsync("//HomePage");
        }
        else
        {
            GoToAsync("//LoginPage");
        }
    }
}
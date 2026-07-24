using DomMoveisApp.Application.DTOs;
using DomMoveisApp.Application.Services.Interfaces;
using System.Windows.Input;

namespace DomMoveisApp.Presentation.ViewModels;

public class HomeViewModel : BaseViewModel
{
    private readonly IAuthService _authService;
    private readonly IUserService _userService;

    private UserDto? _user;   
    public UserDto? User
    {
        get => _user;
        set => SetValue(ref _user, value);
    }

    public ICommand LogoutCommand { get; }

    public HomeViewModel(IAuthService authService, IUserService userService)
    {
        _authService = authService;
        _userService = userService;
        LogoutCommand = new Command(async () => await LogoutAsync());
    }

    public async Task LoadUserAsync()
    {
        if (IsBusy) return;

        try
        {
            IsBusy = true;
            if (_authService.IsAuthenticated)
            {
                User = _authService.CurrentUser ?? await _userService.GetCurrentUserAsync();
            }
        }
        catch (Exception ex)
        {
            await ShowAlertAsync("Erro", ex.Message);
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task LogoutAsync()
    {
        if (IsBusy) return;

        try
        {
            IsBusy = true;
            await _authService.LogoutAsync();
            await Shell.Current.GoToAsync("//LoginPage");
        }
        catch (Exception ex)
        {
            await ShowAlertAsync("Erro", ex.Message);
        }
        finally
        {
            IsBusy = false;
        }
    }

    // ✅ Método auxiliar para exibir alertas – compatível com .NET MAUI moderno
    private static async Task ShowAlertAsync(string title, string message)
    {
        var currentPage = Shell.Current.CurrentPage;
        if (currentPage != null)
        {
            await currentPage.DisplayAlertAsync(title, message, "OK");
        }
        else
        {
            // Fallback: usa o primeiro Window (caso Shell não esteja disponível)
            var window = Application.Current?.Windows.FirstOrDefault();
            if (window?.Page != null)
            {
                await window.Page.DisplayAlertAsync(title, message, "OK");
            }
        }
    }
}
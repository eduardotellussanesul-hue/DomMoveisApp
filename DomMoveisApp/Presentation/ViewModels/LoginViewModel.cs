using DomMoveisApp.Application.DTOs;
using DomMoveisApp.Application.Services.Interfaces;
using System.Windows.Input;

namespace DomMoveisApp.Presentation.ViewModels;

public class LoginViewModel : BaseViewModel
{
    private readonly IAuthService _authService;

    private string _email;
    public string Email
    {
        get => _email;
        set => SetValue(ref _email, value);
    }

    private string _senha;
    public string Senha
    {
        get => _senha;
        set => SetValue(ref _senha, value);
    }

    private string _errorMessage;
    public string ErrorMessage
    {
        get => _errorMessage;
        set => SetValue(ref _errorMessage, value);
    }

    public bool HasError => !string.IsNullOrEmpty(ErrorMessage);

    public ICommand LoginCommand { get; }

    public LoginViewModel(IAuthService authService)
    {
        _authService = authService;
        LoginCommand = new Command(async () => await LoginAsync());
    }

    private async Task LoginAsync()
    {
        if (IsBusy) return;

        try
        {
            IsBusy = true;
            ErrorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Senha))
            {
                ErrorMessage = "Preencha email e senha";
                return;
            }

            var result = await _authService.LoginAsync(Email, Senha);

            if (result.Success)
            {
                // Navega para Home via Shell
                await Shell.Current.GoToAsync("//HomePage");
            }
            else
            {
                ErrorMessage = result.Message ?? "Erro ao fazer login";
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }
}
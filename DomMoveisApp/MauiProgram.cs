using DomMoveisApp.Application.Services.Implementations;
using DomMoveisApp.Application.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using DomMoveisApp.Infrastructure.Networking;
using DomMoveisApp.Presentation.ViewModels;
using DomMoveisApp.Presentation.Views;
using Microsoft.Extensions.Logging;

namespace DomMoveisApp;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        // Registra HttpClient manualmente
        builder.Services.AddSingleton<HttpClient>(sp =>
        {
            var client = new HttpClient();
            client.BaseAddress = new Uri("https://dommoveis.store/api/");
            client.DefaultRequestHeaders.Add("Accept", "application/json");
            return client;
        });

        // Registra ApiClient (se necessário) - pode receber HttpClient no construtor
        builder.Services.AddScoped<ApiClient>();

        builder.Services.AddSingleton<AppShell>();
        builder.Services.AddSingleton<TokenManager>();

        builder.Services.AddScoped<IAuthService, AuthService>();
        builder.Services.AddScoped<IUserService, UserService>();

        builder.Services.AddTransient<LoginViewModel>();
        builder.Services.AddTransient<HomeViewModel>();

        builder.Services.AddTransient<LoginPage>();
        builder.Services.AddTransient<HomePage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
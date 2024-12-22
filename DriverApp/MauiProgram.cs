using DriverApp.Models;
using DriverApp.Services;
using DriverApp.ViewModels;
using DriverApp.Views;
using Microsoft.Extensions.Logging;

namespace DriverApp
{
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

            // Registering services
            builder.Services
                .AddSingleton<Login>()
                .AddSingleton<LoginViewModel>()
                .AddTransient<CurrentUser>()
                .AddTransient<CurrentUserViewModel>()
                .AddSingleton<AuthenticationService>()
                .AddSingleton<AppState>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}

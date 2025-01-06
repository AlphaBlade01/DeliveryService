using ManagerApp.Models;
using ManagerApp.Services;
using ManagerApp.ViewModels;
using ManagerApp.Views;
using Microsoft.Extensions.Logging;

namespace ManagerApp;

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
            .AddTransient<Orders>()
            .AddTransient<OrdersViewModel>()
            .AddTransient<OrderManagement>()
            .AddTransient<OrderManagementViewModel>()
            .AddTransient<CustomerManagement>()
            .AddTransient<CustomerManagementViewModel>()
            .AddTransient<Customers>()
            .AddTransient<CustomersViewModel>()
            .AddSingleton<OrderService>()
            .AddSingleton<DriverService>()
            .AddSingleton<CustomerService>()
            .AddSingleton<AuthenticationService>()
            .AddSingleton<AppState>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}

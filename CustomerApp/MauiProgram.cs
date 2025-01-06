using CustomerApp.Models;
using CustomerApp.Services;
using CustomerApp.ViewModels;
using CustomerApp.Views;
using Microsoft.Extensions.Logging;
using Syncfusion.Maui.Core.Hosting;

namespace CustomerApp
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureSyncfusionCore()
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
                .AddTransient<OrderDetails>()
                .AddTransient<OrderDetailsViewModel>()
                .AddTransient<Conversations>()
                .AddTransient<ConversationsViewModel>()
                .AddTransient<Chat>()
                .AddTransient<ChatViewModel>()
                .AddTransient<Tracking>()
                .AddTransient<TrackingViewModel>()
                .AddSingleton<AuthenticationService>()
                .AddSingleton<ConversationService>()
                .AddSingleton<TrackingService>()
                .AddSingleton<AppState>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}

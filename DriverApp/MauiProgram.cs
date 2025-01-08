using DriverApp.Interfaces;
using DriverApp.Models;
#if ANDROID
using DriverApp.Platforms.Android;
#endif
using DriverApp.Services;
using DriverApp.ViewModels;
using DriverApp.Views;
using Microsoft.Extensions.Logging;
using Syncfusion.Maui.Core.Hosting;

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
                })
                .ConfigureSyncfusionCore();

            // Registering services
            builder.Services
                .AddSingleton<Login>()
                .AddSingleton<LoginViewModel>()
                .AddTransient<CurrentUser>()
                .AddTransient<CurrentUserViewModel>()
                .AddTransient<Conversations>()
                .AddTransient<ConversationsViewModel>()
                .AddTransient<Chat>()
                .AddTransient<ChatViewModel>()
                .AddTransient<Tracking>()
                .AddTransient<TrackingViewModel>()
                .AddTransient<Navigation>()
                .AddTransient<NavigationViewModel>()
                .AddTransient<Delivery>()
                .AddTransient<DeliveryViewModel>()
                .AddTransient<OrderService>()
                .AddTransient<LocationService>()
                .AddSingleton<TrackingService>()
                .AddSingleton<AuthenticationService>()
                .AddSingleton<ConversationService>()
                .AddSingleton<AppState>();
#if ANDROID
            builder.Services.AddSingleton<ITrackingServiceHandler, AndroidTrackingServiceHandler>();
#endif

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}

using Android;
using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;
using Android.Runtime;
using AndroidX.Annotations;
using AndroidX.AppCompat.App;
using AndroidX.Core.App;
using AndroidX.Core.Content;
using DriverApp.Interfaces;
using DriverApp.Services;
using AlertDialog = AndroidX.AppCompat.App.AlertDialog;
using Application = Android.App.Application;
using Location = Microsoft.Maui.Devices.Sensors.Location;
using RequiresPermissionAttribute = AndroidX.Annotations.RequiresPermissionAttribute;

namespace DriverApp.Platforms.Android;

internal class AndroidTrackingServiceHandler : ITrackingServiceHandler
{
    public void StartService()
    {
        // Start android tracking service
        Intent intent = new(Application.Context, typeof(AndroidTrackingService));
        intent.SetAction("START_SERVICE");
#if ANDROID26_0_OR_GREATER
        Application.Context.StartForegroundService(intent);
#endif
    }

    public void StopService()
    {
        // Stop android tracking service
        Intent intent = new(Application.Context, typeof(AndroidTrackingService));
        intent.SetAction("STOP_SERVICE");
        Application.Context.StopService(intent);
    }
}

[Service(ForegroundServiceType = global::Android.Content.PM.ForegroundService.TypeLocation)]
internal class AndroidTrackingService : Service
{
    const string CHANNEL_ID = "tracker"; // notification channel ID
    TrackingService trackingService;
    bool running = false;

    public AndroidTrackingService()
    { // Fetch tracking service from service container for dependency injection
        trackingService = IPlatformApplication.Current.Services.GetService<TrackingService>();
    }

    private Notification CreateNotification()
    {
        if (Build.VERSION.SdkInt >= BuildVersionCodes.O)
        { // Create notification channel if android version requires it (version >= 26)
            NotificationChannel channel = new NotificationChannel(CHANNEL_ID, "Tracking", NotificationImportance.Default);
            var manager = (NotificationManager?)GetSystemService(NotificationService);
            manager?.CreateNotificationChannel(channel);
        }
        // Create notification to start service with
        Notification notification = new Notification.Builder(this, CHANNEL_ID)
            .SetContentTitle("Tracking")
            .SetContentText("Location is being monitored")
            .SetSmallIcon(Resource.Drawable.notification_bg)
            .Build();
        return notification;
    }

    private async Task<PermissionStatus> CheckPermissions()
    {
        // Check location permission & request if not granted
        PermissionStatus locationStatus = await Permissions.CheckStatusAsync<Permissions.LocationAlways>();
        if (locationStatus != PermissionStatus.Granted)
        {
            return await Permissions.RequestAsync<Permissions.LocationAlways>();
        }
        return PermissionStatus.Granted; // Permission already granted
    }

    [return: GeneratedEnum]
    public override StartCommandResult OnStartCommand(Intent? intent, [GeneratedEnum] StartCommandFlags flags, int startId)
    {
        Task.Run(async () =>
        {
            // Ensure app has location permissions
            PermissionStatus permissionStatus = await CheckPermissions();
            if (permissionStatus != PermissionStatus.Granted)
            { // Stop service if permission not given
                StopSelf();
                return;
            }

            // Send service notification then start updates
            StartForeground(1, CreateNotification());
            running = true;
            while (running)
            { // Periodically send location updates to tracking service
                Location? location = await Geolocation.Default.GetLocationAsync();
                if (location == null) continue;
                trackingService.SendUpdate(new()
                {
                    Latitude = location.Latitude,
                    Longitude = location.Longitude,
                });
                await Task.Delay(5000); // 5 second cooldown between updates
            }
        });

        return StartCommandResult.Sticky;
    }

    public override void OnDestroy()
    { 
        // Stop service from running
        running = false;
        base.OnDestroy();
    }

    public override IBinder? OnBind(Intent? intent)
    {
        return null;
    }
}
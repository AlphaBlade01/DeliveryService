using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CustomerApp.Models;
using CustomerApp.Services;
using Syncfusion.Maui.Maps;
using System.Collections.ObjectModel;
using Location = CustomerApp.Models.Location;

namespace CustomerApp.ViewModels;

[QueryProperty(nameof(Order), "Order")]
public partial class TrackingViewModel : ObservableObject
{
    private bool isFirstUpdate = true;

    [ObservableProperty]
    public MapLatLng centre = new();

    [ObservableProperty]
    public ObservableCollection<MapMarker> markers = [];

    [ObservableProperty]
    public Order order;

    public TrackingViewModel(TrackingService trackingService)
    {
        // Binding handler to UpdateReceived event
        trackingService.UpdateReceived += OnLocationUpdate;
    }

    private void OnLocationUpdate(object sender, Location newLocation)
    {
        // Get previous marker and check whether the map should centre onto the marker
        MapMarker? previousMarker = Markers.FirstOrDefault();
        // centre if first update or previous marker location = map centre's location
        bool shouldCentre = isFirstUpdate            
            || Centre.Latitude == previousMarker?.Latitude
            && Centre.Longitude == previousMarker?.Longitude;
        // Updating marker to contain new location
        Markers = [new MapMarker {
            Latitude = newLocation.Latitude,
            Longitude = newLocation.Longitude 
        }];
        if (shouldCentre) CentreMap(); // Centre map if should centre
        if (isFirstUpdate) isFirstUpdate = false; // Toggle firstupdate to false for future updates
    }

    [RelayCommand]
    public void CentreMap()
    {
        // Set map to centre on the marker's position
        var marker = Markers.FirstOrDefault();
        if (marker == null) return;
        Centre = new MapLatLng(marker.Latitude, marker.Longitude);
    }
}

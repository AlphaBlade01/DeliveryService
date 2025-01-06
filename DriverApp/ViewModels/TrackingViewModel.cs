using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DriverApp.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DriverApp.ViewModels;

public partial class TrackingViewModel : ObservableObject
{
    ITrackingServiceHandler trackingService;
    bool trackingEnabled = false;
    // Notify view to update listeners when new TrackingEnabled property set
    bool TrackingEnabled
    {
        get => trackingEnabled;
        set
        {
            if (trackingEnabled != value)
            {
                trackingEnabled = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(Action));
                OnPropertyChanged(nameof(ButtonColour));
            }
        }
    }
    public string Action => trackingEnabled ? "Stop" : "Start";
    public Color ButtonColour => trackingEnabled ? Colors.Red : Colors.Green;

    public TrackingViewModel(ITrackingServiceHandler trackingService)
    {
        this.trackingService = trackingService;
    }

    [RelayCommand]
    public void ToggleTracking()
    {
        // Start or stop service based on its current state
        if (trackingEnabled)
            trackingService.StopService();
        else
            trackingService.StartService();
        // Toggle property representing its state
        TrackingEnabled = !TrackingEnabled;
    }
}

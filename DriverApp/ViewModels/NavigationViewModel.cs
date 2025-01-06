using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DriverApp.Interfaces;
using DriverApp.Models;
using DriverApp.Services;
using System.Collections.ObjectModel;
using Location = DriverApp.Models.Location;

namespace DriverApp.ViewModels;

public partial class NavigationViewModel : ObservableObject
{
    private LocationService locationService;
    private OrderService orderService;
    ITrackingServiceHandler trackingService;

    Task? updatingInstructionsThread;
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

    [ObservableProperty]
    public ObservableCollection<Location> route = [];
    public Queue<Order> Orders { get; set; } = new();
    public Queue<Instruction> Instructions { get; set; } = new();
    public Order? ActiveOrder => Orders.FirstOrDefault();
    public Instruction? ActiveInstruction => Instructions.FirstOrDefault();

    public NavigationViewModel(LocationService locationService, OrderService orderService, ITrackingServiceHandler trackingService)
    {
        this.locationService = locationService;
        this.orderService = orderService;
        this.trackingService = trackingService;
    }

    [RelayCommand]
    public async Task MarkDelivered()
    {
        if (ActiveOrder == null) return;
        await orderService.ChangeStatus(ActiveOrder.Id, OrderStatus.Delivered);
    }

    [RelayCommand]
    public void ToggleTracking()
    {
        // Start or stop service based on its current state
        if (trackingEnabled)
            trackingService.StopService();
        else
        {
            trackingService.StartService();
            // Set first order in queue to heading towards dest if exists & service starting
            if (ActiveOrder != null)
                _ = orderService.ChangeStatus(ActiveOrder.Id, OrderStatus.HeadingTowardsDest);
        }
        // Toggle property representing its state
        TrackingEnabled = !TrackingEnabled;
    }

    private async Task CalculateRoute()
    {
        // Fetch location of device
        Location? current = await Geolocation.GetLocationAsync();
        if (current == null || ActiveOrder == null) return; // Exit if no order or device location
        
        // Fetch destination location & route information
        Location destination = await locationService.GetCoords(ActiveOrder.Customer.Address);
        Paths paths = await locationService.GetRoute(current, destination);

        // Set route and instructions of view then start instruction updates
        // Cancel old task
        Route = new(paths.Points);
        Instructions = new(paths.Instructions);
        updatingInstructionsThread = Task.Run(StartInstructions);
    }

    private async Task StartInstructions()
    {

    }
}

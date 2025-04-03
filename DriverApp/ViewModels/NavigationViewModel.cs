using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DriverApp.Interfaces;
using DriverApp.Models;
using DriverApp.Services;
using Syncfusion.Maui.Maps;
using System.Collections.ObjectModel;
using Location = DriverApp.Models.Location;

namespace DriverApp.ViewModels;

public partial class NavigationViewModel : ObservableObject
{
    private LocationService locationService;
    private OrderService orderService;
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

    [ObservableProperty]
    public ObservableCollection<MapLatLng> route = [];
    [ObservableProperty]
    public MapLatLng centre = new();
    [ObservableProperty]
    public ObservableCollection<MapMarker> markers = [];
    public Queue<Order> Orders { get; set; } = new();
    public Queue<Instruction> Instructions { get; set; } = new();
    public Order? ActiveOrder => Orders.FirstOrDefault();
    public Instruction? ActiveInstruction => Instructions.FirstOrDefault();

    public NavigationViewModel(LocationService locationService, AppState appState,
        OrderService orderService, ITrackingServiceHandler trackingService)
    {
        this.locationService = locationService;
        this.orderService = orderService;
        this.trackingService = trackingService;
        Orders = new(appState.Orders); // Assign driver's assigned orders to orders queue
        _ = CalculateRoute(); // Calculate route for first order in queue
        _ = CentreMap();
    }

    [RelayCommand]
    public async Task MarkDelivered()
    {
        // Change active order's status to delivered, if exists, and dequeue
        if (ActiveOrder == null) return;
        await orderService.ChangeStatus(Orders.Dequeue().Id, OrderStatus.Delivered);
        if (!Orders.Any()) return; // Return if no orders left in queue

        // Mark new active order as heading towards destination
        await orderService.ChangeStatus(ActiveOrder.Id, OrderStatus.HeadingTowardsDest);
        await CalculateRoute(); // Calculate new order's route
        OnPropertyChanged(nameof(ActiveOrder)); // Update active order in bound view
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
            {
                _ = orderService.ChangeStatus(ActiveOrder.Id, OrderStatus.HeadingTowardsDest);
                _ = Task.Run(StartInstructions); // Run instruction update loop for new route
            }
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
        Services.Path paths = await locationService.GetRoute(current, destination);

        // Set route and instructions of view then start instruction updates
        Route = new(paths.Points.Select(p => new MapLatLng(p.Latitude, p.Longitude)));
        Instructions = new(paths.Instructions);
    }

    /// <summary>
    /// Runs loop to update instruction after active instruction's time is up
    /// </summary>
    private async Task StartInstructions()
    {
        OnPropertyChanged(nameof(ActiveInstruction)); // Display first instruction
        while (Instructions.Any()) // Run loop while instructions queue not empty
        {
            await Task.Delay(ActiveInstruction.Time); // Wait until current instruction finished
            Instruction instruction = Instructions.Dequeue(); // Dequeue old instruction
            OnPropertyChanged(nameof(ActiveInstruction)); // Update displayed instruction
        }
    }

    private async Task CentreMap()
    {
        // Indefinitely centre map to driver's location
        while (true)
        {
            // Fetch device's location
            Location? location = await Geolocation.GetLocationAsync();
            if (location == null) return;

            // Update centre and map marking
            Centre = new(location.Latitude, location.Longitude);
            Markers = [new() { Latitude = location.Latitude, Longitude = location.Longitude }];

            await Task.Delay(1000); // Wait before next centre update
        }
    }
}

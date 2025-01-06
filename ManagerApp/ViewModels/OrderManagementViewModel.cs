using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ManagerApp.Models;
using ManagerApp.Services;
using System.Diagnostics;

namespace ManagerApp.ViewModels;


[QueryProperty(nameof(OrderId), "id")]
public partial class OrderManagementViewModel : ObservableObject
{
    private OrderService orderService;
    private DriverService driverService;

    public int orderId { get; set; }
    public int OrderId { 
        get => orderId; 
        set { orderId = value; LoadOrder(); } // Load order when ID passed through to view
    }
    [ObservableProperty]
    public Order order;
    [ObservableProperty]
    public int driverId;
    public bool HasDriver => Order?.DriverId != null;

    // Text for each button paired with its corresponding status
    public Dictionary<string, OrderStatus> actionButtons = new()
    {
        { "Cancel", OrderStatus.Cancelled },
        { "Finish", OrderStatus.Delivered },
        { "Mark Purchased", OrderStatus.Processing },
        { "Despatch", OrderStatus.OutForDelivery }
    };
    public IEnumerable<KeyValuePair<string, OrderStatus>> ActionButtons => actionButtons;

    public OrderManagementViewModel(OrderService orderService, DriverService driverService)
    {
        this.orderService = orderService;
        this.driverService = driverService;
    }

    private async Task LoadOrder()
    { // set bindable property to fetched order details
        Order = await orderService.GetOrderDetails(OrderId);
        OnPropertyChanged(nameof(HasDriver));
    }

    [RelayCommand]
    public async Task ChangeStatus(OrderStatus status)
    {
        await orderService.UpdateStatus(OrderId, status);
    }

    [RelayCommand]
    public async Task AssignDriver()
    {
        if (DriverId <= 0)
        { // Exit if driver ID outside valid range
            Debug.WriteLine("Invalid driver ID");
            return;
        }
        await driverService.AssignOrder(OrderId, DriverId);
    }
}

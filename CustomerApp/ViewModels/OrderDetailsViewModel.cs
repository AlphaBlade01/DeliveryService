using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CustomerApp.Models;
using CustomerApp.Views;

namespace CustomerApp.ViewModels;

[QueryProperty(nameof(Order), "Order")]
public partial class OrderDetailsViewModel : ObservableObject
{
    [ObservableProperty]
    public Order order;
    [ObservableProperty]
    public float shippingCost;
    [ObservableProperty]
    public bool hasArrivalTime;

    partial void OnOrderChanged(Order value)
    {
        ShippingCost = value.TotalCost - value.Product.Price;
        HasArrivalTime = value.ExpectedArrival != null;
    }

    [RelayCommand]
    public async Task OpenTracking()
    {
        // Navigate to tracking page sending viewing order as a parameter
        await Shell.Current.GoToAsync(nameof(Tracking), new ShellNavigationQueryParameters()
        {
            { nameof(Order), Order }
        });
    }
}

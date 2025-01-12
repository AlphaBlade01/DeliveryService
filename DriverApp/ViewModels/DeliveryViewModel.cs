using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DriverApp.Models;
using DriverApp.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DriverApp.ViewModels;

public partial class DeliveryViewModel : ObservableObject
{
    [ObservableProperty]
    public List<Order> orders;
    public bool HasOrders => Orders.Count != 0;

    public DeliveryViewModel(AppState appState)
    {
        Orders = appState.Orders;
    }

    [RelayCommand]
    public async Task OpenNavigation()
    { // Navigate to Navigation page
        await Shell.Current.GoToAsync(nameof(Navigation));
    }
}

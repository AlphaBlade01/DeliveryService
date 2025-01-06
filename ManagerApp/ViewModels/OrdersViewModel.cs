using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ManagerApp.Models;
using ManagerApp.Services;
using ManagerApp.Views;

namespace ManagerApp.ViewModels;

public partial class OrdersViewModel : ObservableObject
{
    private OrderService orderService;

    [ObservableProperty]
    public List<Order> orders;

    public OrdersViewModel(OrderService orderService)
    {
        this.orderService = orderService;
        LoadOrders();
    }

    private async Task LoadOrders()
    {
        Orders = await orderService.GetAllOrders();
    }

    [RelayCommand]
    public async Task ViewOrder(int id)
    {
        await Shell.Current.GoToAsync($"{nameof(OrderManagement)}?id={id}");
    }
}

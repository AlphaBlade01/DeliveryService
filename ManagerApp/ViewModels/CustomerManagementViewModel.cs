using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ManagerApp.Models;
using ManagerApp.Services;
using ManagerApp.Views;

namespace ManagerApp.ViewModels;

[QueryProperty(nameof(Customer), "Customer")]
public partial class CustomerManagementViewModel : ObservableObject
{
    private CustomerService customerService;

    public Customer customer;
    public Customer Customer
    {
        get => customer;
        set
        { // Setter for when customer is set by navigational parameters
            customer = value;
            OnPropertyChanged(); // Notify view to update display
            _ = LoadOrders(); // Load customer orders
        }
    }
    [ObservableProperty]
    public List<Order> orders;

    public CustomerManagementViewModel(CustomerService customerService)
    {
        this.customerService = customerService;
    }

    private async Task LoadOrders()
    { // Set orders to contain customer's fetched orders
        Orders = await customerService.GetCustomerOrders(Customer.CustomerId);
    }

    [RelayCommand]
    public async Task DeleteCustomer()
    { // Call delete method in customer service
        await customerService.DeleteCustomer(Customer.CustomerId);
    }

    [RelayCommand]
    public async Task ViewOrder(int orderId)
    { // Navigate to order management page with clicked order id as parameter
        await Shell.Current.GoToAsync($"{nameof(OrderManagement)}?id={orderId}");
    }
}

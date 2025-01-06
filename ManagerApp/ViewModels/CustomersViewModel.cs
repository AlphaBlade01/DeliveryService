using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ManagerApp.Models;
using ManagerApp.Services;
using ManagerApp.Views;

namespace ManagerApp.ViewModels;

public partial class CustomersViewModel : ObservableObject
{
    private CustomerService customerService;

    [ObservableProperty]
    public List<Customer> customers;

    public CustomersViewModel(CustomerService customerService)
    {
        this.customerService = customerService;
        LoadCustomers();
    }

    private async Task LoadCustomers()
    {
        Customers = await customerService.GetAllCustomers();
    }

    [RelayCommand]
    public async Task ViewCustomer(int id)
    {
        // Navigate to customer management page with clicked customer as a parameter
        await Shell.Current.GoToAsync(nameof(CustomerManagement), new ShellNavigationQueryParameters()
        {
            { "Customer", customers.First(c => c.CustomerId == id) },
        });
    }
}

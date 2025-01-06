using ManagerApp.Models;
using System.Net.Http.Json;

namespace ManagerApp.Services;

public class CustomerService
{
    private const string GET_CUSTOMERS_URL = "customer/getcustomers/";
    private const string GET_CUSTOMER_ORDERS_URL = "customer/getorders/";
    private const string DELETE_CUSTOMER_URL = "customer/delete/";
    private AppState appState;

    public CustomerService(AppState appState)
    {
        this.appState = appState;
    }

    public async Task<List<Customer>> GetAllCustomers()
    {
        // Fetch customers from server through API endpoint
        HttpClient client = appState.AuthenticatedUser.HttpClient;
        HttpResponseMessage response = await client.GetAsync(AppState.API_BASE_URL + GET_CUSTOMERS_URL);

        // Parse response into list of customer model & return
        List<Customer> customers = await response.Content.ReadFromJsonAsync<List<Customer>>() ?? [];
        return customers;
    }

    public async Task<List<Order>> GetCustomerOrders(int id)
    {
        // Fetch customer orders from server through API endpoint
        HttpClient client = appState.AuthenticatedUser.HttpClient;
        string url = $"{AppState.API_BASE_URL}{GET_CUSTOMER_ORDERS_URL}?id={id}";
        HttpResponseMessage response = await client.GetAsync(url);

        // Parse response into list of order model & return result
        List<Order> orders = await response.Content.ReadFromJsonAsync<List<Order>>() ?? [];
        return orders;
    }

    public async Task DeleteCustomer(int id)
    {
        // Send delete request to delete customer endpoint
        HttpClient client = appState.AuthenticatedUser.HttpClient;
        await client.DeleteAsync($"{AppState.API_BASE_URL}{DELETE_CUSTOMER_URL}?id={id}");
    }
}

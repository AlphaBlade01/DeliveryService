using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CustomerApp.Models;
using CustomerApp.Views;
using System.Collections.ObjectModel;
using System.Net.Http.Json;

namespace CustomerApp.ViewModels;

public partial class OrdersViewModel : ObservableObject
{
    // API endpoint to fetch user's orders
    private const string GET_ORDERS_ENDPOINT = "customer/getorders";
    private AppState appState;
    private bool IsFiltersMenuOpen = false;
    public VerticalStackLayout FiltersMenu;
    public BoxView Overlay;

    [ObservableProperty]
    public ObservableCollection<Order> filteredOrders = [];

    [ObservableProperty]
    public FilterOptions filteringOptions = new();

    [ObservableProperty]
    public string searchQuery = "";

    [ObservableProperty]
    public ObservableCollection<OrderFilterTab> filterTabs = [
        new("Unprocessed", [OrderStatus.PaymentPending, OrderStatus.Processing], true),
        new("Despatched", [OrderStatus.OutForDelivery, OrderStatus.HeadingTowardsDest]),
        new("Delivered", [OrderStatus.Delivered]),
        new("Cancelled", [OrderStatus.Cancelled])
    ];


    public OrdersViewModel(AppState appState)
    {
        // Initialise app state property & orders lists
        this.appState = appState;
        _ = InitialiseOrders();
    }

    public async Task InitialiseOrders()
    {
        try
        {
            // Send authorised request to server to get user's orders
            HttpClient httpClient = appState.AuthenticatedUser.HttpClient;
            HttpResponseMessage response = await httpClient.GetAsync(AppState.API_BASE_URL + GET_ORDERS_ENDPOINT);
            response.EnsureSuccessStatusCode(); // Error if response errors

            // Read response as a potential list of orders & exit if no body
            List<Order>? orders = await response.Content.ReadFromJsonAsync<List<Order>>();
            if (orders == null) return;

            // Initialise orders to hold response & filtered orders to hold orders for first tab
            appState.Orders = orders;
            FilteredOrders = new(orders.Where(o => o.Status == OrderStatus.PaymentPending 
                                     || o.Status == OrderStatus.Processing));
        }
        catch (Exception ex)
        {
            // Output error if fetching orders fails
            Console.WriteLine($"Error fetching orders\n{ex.Message}");
        }
    }

    [RelayCommand]
    public void ApplyFilters()
    {
        // Start off with orders in current tab
        FilteredOrders = new(ApplyTabFilter()
            // Select where orders meet filter flyout requirements
            .Where(o => (FilteringOptions.LowestPrice == null || o.TotalCost >= FilteringOptions.LowestPrice)
                    && (FilteringOptions.HighestPrice == null || o.TotalCost <= FilteringOptions.HighestPrice)
                    && (FilteringOptions.OrderDate == null || o.PlacementDate.Date == FilteringOptions.OrderDate?.Date))
            // Select where orders meet search requirements
            .Where(o => o.Product.Name.ToLower().Contains(SearchQuery.ToLower())));
    }

    [RelayCommand]
    public void SelectTab(string name)
    {
        // Fetch newly selected tab
        OrderFilterTab? newTab = FilterTabs.Where(t => t.Name == name).FirstOrDefault();
        if (newTab == null) return;

        // Deselect all tabs, then select new tab
        foreach (OrderFilterTab tab in FilterTabs)
        {
            tab.IsSelected = false;
        }
        newTab.IsSelected = true;
        ApplyFilters();
    }

    [RelayCommand]
    public async Task ToggleFiltersMenu()
    {
        // Calculate new values based on menu's state
        int position = IsFiltersMenuOpen ? 300 : 0;
        double opacity = IsFiltersMenuOpen ? 0 : 0.5;
        // Run translation and overlay animations
        Overlay.IsVisible = true;
        await Task.WhenAll([
            FiltersMenu.TranslateTo(position, 0),
            Overlay.FadeTo(opacity)
        ]);
        // Toggle open variable & overlay visibility
        IsFiltersMenuOpen = !IsFiltersMenuOpen;
        Overlay.IsVisible = IsFiltersMenuOpen;
    }

    [RelayCommand]
    public void ClearDate()
    {
        FilteringOptions.OrderDate = null;
        ApplyFilters();
    }

    [RelayCommand]
    public void ClearLowestPrice()
    {
        FilteringOptions.LowestPrice = null;
        ApplyFilters();
    }

    [RelayCommand]
    public void ClearHighestPrice()
    {
        FilteringOptions.HighestPrice = null;
        ApplyFilters();
    }

    [RelayCommand]
    public void Details(int orderId)
    {
        // Fetch order from id
        Order? order = appState.Orders.FirstOrDefault(o => o.Id == orderId);
        if (order == null) return;
        // Navigate to details page, passing orders through
        Shell.Current.GoToAsync(nameof(OrderDetails), new ShellNavigationQueryParameters()
        {
            { nameof(Order), order }
        });
    }

    /// <summary>
    /// Fetches orders which meet tab's filter criteria
    /// </summary>
    /// <returns>Filtered list of orders</returns>
    private List<Order> ApplyTabFilter()
    {
        // Fetch selected tab if none supplied & return empty list if none selected
        OrderFilterTab? tab = FilterTabs.Where(t => t.IsSelected).FirstOrDefault();
        if (tab == null) return [];
        // Return orders where status meets tab criteria
        return appState.Orders.Where(o => tab.Filter.Contains(o.Status)).ToList();
    }
}

using CustomerApp.ViewModels;

namespace CustomerApp.Views;

public partial class Orders : ContentPage
{
	private OrdersViewModel viewModel;

	public Orders(OrdersViewModel viewmodel)
	{
		InitializeComponent();
		BindingContext = viewmodel;
		viewmodel.FiltersMenu = FiltersMenu;
		viewmodel.Overlay = Overlay;
		viewModel = viewmodel;
	}

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await viewModel.InitialiseOrders();
        viewModel.ApplyFilters();
    }
}
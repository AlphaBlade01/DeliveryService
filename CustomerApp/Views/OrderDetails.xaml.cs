using CustomerApp.ViewModels;

namespace CustomerApp.Views;

public partial class OrderDetails : ContentPage
{
	public OrderDetails(OrderDetailsViewModel viewmodel)
	{
		InitializeComponent();
		BindingContext = viewmodel;
	}
}
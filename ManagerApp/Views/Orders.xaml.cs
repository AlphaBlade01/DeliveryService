using ManagerApp.ViewModels;

namespace ManagerApp.Views;

public partial class Orders : ContentPage
{
	public Orders(OrdersViewModel viewmodel)
	{
		InitializeComponent();
		BindingContext = viewmodel;
	}
}
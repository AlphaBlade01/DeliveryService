using ManagerApp.ViewModels;

namespace ManagerApp.Views;

public partial class OrderManagement : ContentPage
{
	public OrderManagement(OrderManagementViewModel viewmodel)
	{
		InitializeComponent();
		BindingContext = viewmodel;
	}
}
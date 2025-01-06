using ManagerApp.ViewModels;

namespace ManagerApp.Views;

public partial class CustomerManagement : ContentPage
{
	public CustomerManagement(CustomerManagementViewModel viewmodel)
	{
		InitializeComponent();
		BindingContext = viewmodel;
	}
}
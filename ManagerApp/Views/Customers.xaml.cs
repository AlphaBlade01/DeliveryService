using ManagerApp.ViewModels;

namespace ManagerApp.Views;

public partial class Customers : ContentPage
{
	public Customers(CustomersViewModel viewmodel)
	{
		InitializeComponent();
		BindingContext = viewmodel;
	}
}
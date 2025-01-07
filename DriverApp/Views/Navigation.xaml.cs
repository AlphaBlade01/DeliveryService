using DriverApp.ViewModels;

namespace DriverApp.Views;

public partial class Navigation : ContentPage
{
	public Navigation(NavigationViewModel viewmodel)
	{
		InitializeComponent();
		BindingContext = viewmodel;
	}
}
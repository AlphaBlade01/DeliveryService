using DriverApp.ViewModels;

namespace DriverApp.Views;

public partial class Login : ContentPage
{
	public Login(LoginViewModel viewmodel)
	{
		InitializeComponent();
		BindingContext = viewmodel;
	}
}

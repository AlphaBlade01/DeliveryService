using CustomerApp.ViewModels;

namespace CustomerApp.Views;

public partial class Login : ContentPage
{
	public Login(LoginViewModel viewmodel)
	{
		InitializeComponent();
		BindingContext = viewmodel;
	}
}

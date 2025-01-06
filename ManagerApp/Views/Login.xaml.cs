using ManagerApp.ViewModels;

namespace ManagerApp.Views;

public partial class Login : ContentPage
{
	public Login(LoginViewModel viewmodel)
	{
		InitializeComponent();
		BindingContext = viewmodel;
	}
}

using ManagerApp.ViewModels;

namespace ManagerApp.Views;

public partial class CurrentUser : ContentPage
{
	public CurrentUser(CurrentUserViewModel viewmodel)
	{
		InitializeComponent();
		BindingContext = viewmodel;
	}
}
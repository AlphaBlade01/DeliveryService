using CustomerApp.ViewModels;

namespace CustomerApp.Views;

public partial class CurrentUser : ContentPage
{
	public CurrentUser(CurrentUserViewModel viewmodel)
	{
		InitializeComponent();
		BindingContext = viewmodel;
	}
}
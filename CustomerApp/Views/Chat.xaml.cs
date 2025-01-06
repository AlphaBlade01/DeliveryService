using CustomerApp.ViewModels;

namespace CustomerApp.Views;

public partial class Chat : ContentPage
{
	public Chat(ChatViewModel viewmodel)
	{
		InitializeComponent();
		BindingContext = viewmodel;
	}
}
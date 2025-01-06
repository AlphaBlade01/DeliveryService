using DriverApp.ViewModels;

namespace DriverApp.Views;

public partial class Chat : ContentPage
{
	public Chat(ChatViewModel viewmodel)
	{
		InitializeComponent();
		BindingContext = viewmodel;
	}
}
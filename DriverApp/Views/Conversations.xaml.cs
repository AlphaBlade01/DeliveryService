using DriverApp.ViewModels;

namespace DriverApp.Views;

public partial class Conversations : ContentPage
{
	public Conversations(ConversationsViewModel viewmodel)
	{
		InitializeComponent();
		BindingContext = viewmodel;
	}
}
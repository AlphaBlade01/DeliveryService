using CustomerApp.ViewModels;

namespace CustomerApp.Views;

public partial class Conversations : ContentPage
{
	public Conversations(ConversationsViewModel viewmodel)
	{
		InitializeComponent();
		BindingContext = viewmodel;
	}
}
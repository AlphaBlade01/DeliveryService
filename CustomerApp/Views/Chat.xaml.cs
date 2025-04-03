using CustomerApp.Services;
using CustomerApp.ViewModels;

namespace CustomerApp.Views;

public partial class Chat : ContentPage
{
	private ChatViewModel viewmodel;
	private ConversationService conversationService;

	public Chat(ChatViewModel viewmodel, ConversationService conversationService)
	{
		InitializeComponent();
		BindingContext = viewmodel;
		this.viewmodel = viewmodel;
		this.conversationService = conversationService;
	}

	protected override void OnAppearing()
	{
		_ = conversationService.Connect(viewmodel.Conversation.Id);
		base.OnAppearing();
	}

	protected override void OnDisappearing()
	{
		_ = conversationService.Disconnect();
		base.OnDisappearing();
	}
}
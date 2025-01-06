using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CustomerApp.Models;
using CustomerApp.Services;
using CustomerApp.Views;
using System.Collections.ObjectModel;

namespace CustomerApp.ViewModels;

public partial class ConversationsViewModel : ObservableObject
{
    private ConversationService conversationService;

    [ObservableProperty]
    public ObservableCollection<Conversation> conversations = [];

    public ConversationsViewModel(ConversationService conversationService)
    {
        this.conversationService = conversationService;
        _ = InitialiseConversations();
    }

    public async Task InitialiseConversations()
    {
        Conversations = new(await conversationService.GetConversations());
    }

    [RelayCommand]
    public void OpenChat(int id)
    {
        // Fetch conversation from ID & make sure it exists
        Conversation? conversation = Conversations.Where(c => c.Id == id).FirstOrDefault();
        if (conversation == null) return;
        // Navigate to chat page with conversation as parameter
        Shell.Current.GoToAsync(nameof(Chat), new ShellNavigationQueryParameters()
        {
            { nameof(Conversation), conversation },
        });
    }
}

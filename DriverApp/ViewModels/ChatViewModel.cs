using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DriverApp.Models;
using DriverApp.Services;

namespace DriverApp.ViewModels;

[QueryProperty(nameof(Conversation), "Conversation")]
public partial class ChatViewModel : ObservableObject
{
    private ConversationService conversationService;
    private AppState appState;

    [ObservableProperty]
    public string chatInput = "";
    [ObservableProperty]
    public Conversation conversation;
    [ObservableProperty]
    public List<string> quickChats = ["I'll be late", "On the way", "Heavy traffic", "I am here", "Leaving it in safe spot"];

    public ChatViewModel(ConversationService conversationService, AppState appState)
    {
        this.conversationService = conversationService;
        this.appState = appState;
    }

    [RelayCommand]
    public async Task SendMessage(string? message)
    {
        // If no message specified, use chat input, then send message if present
        message ??= ChatInput;
        if (message == "") return;
        await conversationService.Send(Conversation.Id, message);
        // Add visually on screen
        Conversation.Messages.Add(new() { 
            Content = message,
            ConversationId = conversation.Id,
            SenderId = appState.AuthenticatedUser.Id,
            SenderName = "You"
        });
        // Clear text input field
        ChatInput = "";
    }
}

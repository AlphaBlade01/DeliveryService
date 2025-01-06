using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;

namespace CustomerApp.Models;

public partial class Conversation : ObservableObject
{
    public int Id { get; set; }
    public int RecipientId { get; set; }
    public string RecipientName { get; set; }
    public List<int> OrderIds { get; set; }
    public string FormattedOrders => string.Join(", ", OrderIds.Select(o => $"#{o}"));
    public string? LastMessage => Messages.LastOrDefault()?.Content;
    [ObservableProperty]
    public ObservableCollection<Message> messages = [];
}

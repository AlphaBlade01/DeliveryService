using CommunityToolkit.Mvvm.ComponentModel;
using CustomerApp.Models;

namespace CustomerApp.ViewModels;

public partial class CurrentUserViewModel : ObservableObject
{
    [ObservableProperty]
    public User? user;

    public CurrentUserViewModel(AppState appState)
    {
        user = appState.AuthenticatedUser;
    }
}

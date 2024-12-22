using CommunityToolkit.Mvvm.ComponentModel;
using ManagerApp.Models;

namespace ManagerApp.ViewModels;

public partial class CurrentUserViewModel : ObservableObject
{
    [ObservableProperty]
    public User? user;

    public CurrentUserViewModel(AppState appState)
    {
        user = appState.AuthenticatedUser;
    }
}

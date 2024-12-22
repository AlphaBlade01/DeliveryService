using CommunityToolkit.Mvvm.ComponentModel;
using DriverApp.Models;

namespace DriverApp.ViewModels;

public partial class CurrentUserViewModel : ObservableObject
{
    [ObservableProperty]
    public User? user;

    public CurrentUserViewModel(AppState appState)
    {
        user = appState.AuthenticatedUser;
    }
}

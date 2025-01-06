using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CustomerApp.Models;
using CustomerApp.Services;
using CustomerApp.Views;
using System.Text.RegularExpressions;

namespace CustomerApp.ViewModels;

public partial class LoginViewModel : ObservableObject
{
    private AuthenticationService authenticationService;
    private const string VALID_EMAIL_PATTERN = @"\S+@([a-z]|[0-9]|-)+\.[0-9]*[a-z]+";

    [ObservableProperty]
    public string email = "";
    [ObservableProperty]
    public string password = "";
    [ObservableProperty]
    public string status = "";

    public LoginViewModel(AuthenticationService authenticationService)
    {
        this.authenticationService = authenticationService;
    }


    [RelayCommand]
    public async Task SubmitLogin()
    {
        // Validate inputted email & password and exit if invalid
        Regex regex = new(VALID_EMAIL_PATTERN);
        if (!regex.IsMatch(Email))
        {
            Status = "Invalid email format. Please enter a valid email address.";
            return;
        }
        if (Password.Trim().Length == 0)
        {
            Status = "Please enter a password.";
            return;
        }

        // Authenticate credentials using authentication service
        User? user = await authenticationService.Authenticate(Email, Password);

        // Redirect to main App Shell if authenticated & valid, otherwise error
        if (user != null)
            if (user.Role == AuthenticationService.REQUIRED_ROLE)
                Application.Current.MainPage = new AppShell();
            else
                Status = "Incorrect type of user. Please try again.";
        else
            Status = "Invalid credentials. Please try again.";
    }
}

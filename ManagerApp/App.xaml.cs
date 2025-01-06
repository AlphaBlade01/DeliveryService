using ManagerApp.ViewModels;
using ManagerApp.Views;

namespace ManagerApp
{
    public partial class App : Application
    {
        public App(Login login)
        {
            InitializeComponent();
            // Set initial main page to be login view
            MainPage = login;
        }
    }
}

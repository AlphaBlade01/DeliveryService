using DriverApp.Views;

namespace DriverApp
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

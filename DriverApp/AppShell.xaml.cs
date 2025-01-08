using DriverApp.Views;

namespace DriverApp
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(Chat), typeof(Chat));
            Routing.RegisterRoute(nameof(Views.Navigation), typeof(Views.Navigation));
        }
    }
}

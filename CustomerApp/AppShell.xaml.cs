using CustomerApp.Views;

namespace CustomerApp
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            // Register routes to be navigated to in app's lifetime
            Routing.RegisterRoute(nameof(OrderDetails), typeof(OrderDetails));
            Routing.RegisterRoute(nameof(Chat), typeof(Chat));
            Routing.RegisterRoute(nameof(Tracking), typeof(Tracking));
        }
    }
}

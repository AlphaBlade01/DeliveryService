using ManagerApp.Views;

namespace ManagerApp
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(OrderManagement), typeof(OrderManagement));
            Routing.RegisterRoute(nameof(CustomerManagement), typeof(CustomerManagement));
        }
    }
}

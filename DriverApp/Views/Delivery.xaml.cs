using DriverApp.ViewModels;

namespace DriverApp.Views;

public partial class Delivery : ContentPage
{
	public Delivery(DeliveryViewModel viewmodel)
	{
		InitializeComponent();
		BindingContext = viewmodel;
	}
}
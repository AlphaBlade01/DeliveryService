using DriverApp.ViewModels;

namespace DriverApp.Views;

public partial class Tracking : ContentPage
{
	public Tracking(TrackingViewModel viewmodel)
	{
		InitializeComponent();
		BindingContext = viewmodel;
	}
}
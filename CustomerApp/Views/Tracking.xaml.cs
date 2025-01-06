using CustomerApp.Services;
using CustomerApp.ViewModels;

namespace CustomerApp.Views;

public partial class Tracking : ContentPage
{
	TrackingService trackingService;
	TrackingViewModel viewModel;

	public Tracking(TrackingViewModel viewmodel, TrackingService trackingService)
	{
		InitializeComponent();
		BindingContext = viewmodel;
		viewModel = viewmodel;
		this.trackingService = trackingService;
	}

    protected override void OnAppearing()
    {
		// Start tracking service listener
		_ = trackingService.ConnectTracking((int)viewModel.Order.DriverId);
        base.OnAppearing();
    }

    protected override void OnDisappearing()
    {
		// Stop tracking service listener
		_ = trackingService.StopTracking();
        base.OnDisappearing();
    }
}
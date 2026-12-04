using Ubuntu_Intelli_Compass.ViewModels;

namespace Ubuntu_Intelli_Compass.Views;

public partial class ConnectAccountPage : ContentPage
{
	public ConnectAccountPage(ConnectAccountViewModel connectAccountViewModel)
	{
		InitializeComponent();

		BindingContext = connectAccountViewModel;
	}
}
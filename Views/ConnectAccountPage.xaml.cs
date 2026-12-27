using Ubuntu_Intelli_Compass.ViewModels;

namespace Ubuntu_Intelli_Compass.Views;

public partial class ConnectAccountPage : ContentPage
{

	private readonly ConnectAccountViewModel _connectAccountViewModel;
	public ConnectAccountPage(ConnectAccountViewModel connectAccountViewModel)
	{
		InitializeComponent();
		_connectAccountViewModel = connectAccountViewModel;
		BindingContext = connectAccountViewModel;
	}
}
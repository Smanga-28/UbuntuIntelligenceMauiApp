using Ubuntu_Intelli_Compass.ViewModels;

namespace Ubuntu_Intelli_Compass.Views;

public partial class LoginPage : ContentPage
{
	private readonly LoginViewModel _loginViewModel;

    public LoginPage(LoginViewModel loginViewModel)
	{
		InitializeComponent();

		_loginViewModel = loginViewModel;

		BindingContext = loginViewModel;

	}
}
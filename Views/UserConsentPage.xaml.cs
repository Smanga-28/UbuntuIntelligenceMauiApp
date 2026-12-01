using Ubuntu_Intelli_Compass.ViewModels;

namespace Ubuntu_Intelli_Compass.Views;

public partial class UserConsentPage : ContentPage
{

	private readonly UserConsentViewModel _userConsentViewModel;
	public UserConsentPage(UserConsentViewModel userConsentViewModel)
	{
		InitializeComponent();

		_userConsentViewModel = userConsentViewModel;

		BindingContext = userConsentViewModel;

	}

    private void OnLearnMoreClicked(object sender, EventArgs e)
    {
		
		
           LearnMorePanel.IsVisible = !LearnMorePanel.IsVisible;
        
    }

    private void OnCloseClicked(object sender, EventArgs e)
    {
		ConsentCard.IsVisible = false;
    }
}

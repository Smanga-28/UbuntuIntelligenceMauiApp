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


    private void OnConsentChanged(object sender, CheckedChangedEventArgs e)
    {
        if (e.Value)
        {
            ConsentValidationLabel.IsVisible = false;
        }
    }

    private async void OnAgreeClicked(object sender, EventArgs e)
    {
        if (!ConsentCheckBox.IsChecked)
        {
            ConsentValidationLabel.IsVisible = true;
            return;
        }

        ConsentValidationLabel.IsVisible = false;

        await DisplayAlert(
            "Consent Received",
            "Thank you for providing your consent.",
            "Continue");

        // Connect your consent database insertion and
        // next-page navigation here.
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

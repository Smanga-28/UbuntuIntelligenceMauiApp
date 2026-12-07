using Ubuntu_Intelli_Compass.ViewModels;
namespace Ubuntu_Intelli_Compass.Views;

public partial class CreatePinPage : ContentPage
{
    private readonly CreatePinViewModel _viewModel;
    public CreatePinPage(CreatePinViewModel viewModel)
	{
		InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    private void OnPinTextChanged(object sender, TextChangedEventArgs e)
    {
        Entry currentEntry = (Entry)sender;
        if (!string.IsNullOrEmpty(e.NewTextValue) && e.NewTextValue.Length > (e.OldTextValue?.Length ?? 0))

        {
            if (currentEntry == PinDigitEntry1)
            {
                PinDigitEntry2.Focus();
            }
            else if (currentEntry == PinDigitEntry2)
            {
                PinDigitEntry3.Focus();
            }
            else if (currentEntry == PinDigitEntry3)
            {
                PinDigitEntry4.Focus();
            }
            else if (currentEntry == PinDigitEntry4)
            {

                PinDigitEntry5.Focus();
            }
            else if (currentEntry == PinDigitEntry5)
            {
                PinDigitEntry6.Focus();
            }

            // Confirm Pin
            else if (currentEntry == ConfirmPinDigitEntry1)
            {
                ConfirmPinDigitEntry2.Focus();
            } 
            else if (currentEntry == ConfirmPinDigitEntry2)
            {
                ConfirmPinDigitEntry3.Focus();
            }
            else if (currentEntry == ConfirmPinDigitEntry3)
            {
                ConfirmPinDigitEntry4.Focus();
            }
            else if (currentEntry == ConfirmPinDigitEntry4)
            {
                ConfirmPinDigitEntry5.Focus();
            }
            else if (currentEntry == ConfirmPinDigitEntry5)
            {
                ConfirmPinDigitEntry6.Focus();
            }
        }
        else if (string.IsNullOrEmpty(e.NewTextValue) || e.NewTextValue.Length < (e.OldTextValue?.Length ?? 0))
        {
            if (currentEntry == PinDigitEntry2)
            {
                PinDigitEntry1.Focus();
            }
            else if (currentEntry == PinDigitEntry3)
            {
                PinDigitEntry2.Focus();
            }
            else if (currentEntry == PinDigitEntry4)
            {
                PinDigitEntry3.Focus();
            }
            else if (currentEntry == PinDigitEntry5)
            {

                PinDigitEntry4.Focus();
            }
            else if (currentEntry == PinDigitEntry6)
            {
                PinDigitEntry5.Focus();
            }

            // Confirm Pin
            else if (currentEntry == ConfirmPinDigitEntry2)
            {
                ConfirmPinDigitEntry1.Focus();
            }
            else if (currentEntry == ConfirmPinDigitEntry3)
            {
                ConfirmPinDigitEntry2.Focus();
            }
            else if (currentEntry == ConfirmPinDigitEntry4)
            {
                ConfirmPinDigitEntry3.Focus();
            }
            else if (currentEntry == ConfirmPinDigitEntry5)
            {
                ConfirmPinDigitEntry4.Focus();
            }
            else if (currentEntry == ConfirmPinDigitEntry6)
            {
                ConfirmPinDigitEntry5.Focus();
            }
        }
    }
    
}
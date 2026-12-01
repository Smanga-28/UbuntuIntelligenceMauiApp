using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Text;
using Ubuntu_Intelli_Compass.Services;

namespace Ubuntu_Intelli_Compass.ViewModels
{
    public partial class UserConsentViewModel : ObservableObject
    {

        [ObservableProperty]
        private bool isConsentGiven;

        [ObservableProperty]
        private bool isLearnMoreVisible;

        [ObservableProperty]
        private string validationMessage = "";

        [ObservableProperty]
        private bool hasValidationMessage;


        private readonly UbuntuDatabaseService _ubuntuDatabaseService;

        public UserConsentViewModel(UbuntuDatabaseService ubuntuDatabaseService)
        {
            _ubuntuDatabaseService = ubuntuDatabaseService;
        }

        [RelayCommand]
        private void LearnMore()
        {
            IsLearnMoreVisible = !IsLearnMoreVisible;
        }

        [RelayCommand]
        private async Task Agree()
        {
            if (!IsConsentGiven)
            {
                ValidationMessage =
                    "Please provide your consent before continuing.";

                HasValidationMessage = true;

                return;
            }

            HasValidationMessage = false;

            // We will insert the consent record into SQLite here. 

            await Shell.Current.DisplayAlert(
                "Consent Received",
                "Thank you for providing your consent.",
                "Continue");
        }
    }
}
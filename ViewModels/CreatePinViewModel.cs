using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Ubuntu_Intelli_Compass.Services;
using Ubuntu_Intelli_Compass.Services.Interfaces;
using Microsoft.Maui.Controls;
using Ubuntu_Intelli_Compass.Models;
using SQLite;


namespace Ubuntu_Intelli_Compass.ViewModels
{
    public partial class CreatePinViewModel: ObservableObject, IQueryAttributable
    {
        private readonly UbuntuDatabaseService _ubuntuDatabaseService;

        private IPinHasher _pinHasher;

        private int _userId;

        [ObservableProperty]
        private string createPinValidationMessage = "";

        [ObservableProperty]
        private string  validationMessage = "";

        [ObservableProperty]
        private bool hasValidatedMessage;

        [ObservableProperty]
        private string pinDigit1 = "";

        [ObservableProperty]
        private string pinDigit2 = "";

        [ObservableProperty]
        private string pinDigit3 = "";
        
        [ObservableProperty]
        private string pinDigit4 = "";

        [ObservableProperty]
        private string pinDigit5 = "";

        [ObservableProperty]
        private string pinDigit6 = "";

        //Comfirm pin
        [ObservableProperty]
        private string confirmPinDigitEntry1 = "";

        [ObservableProperty]
        private string confirmPinDigitEntry2 = "";

        [ObservableProperty]
        private string confirmPinDigitEntry3 = "";

        [ObservableProperty]
        private string confirmPinDigitEntry4 = "";

        [ObservableProperty]
        private string confirmPinDigitEntry5 = "";

        [ObservableProperty]
        private string confirmPinDigitEntry6 = "";

        public CreatePinViewModel(UbuntuDatabaseService ubuntuDatabaseService, IPinHasher pinHasher)
        {
            _ubuntuDatabaseService = ubuntuDatabaseService;

            _pinHasher = pinHasher;
        }

        [RelayCommand]
        private async Task CreatePinButtonAsync()
        {
            Auth auth = new Auth();

            bool isCreated = await CreatePinAsync(auth);

            if (isCreated)
            {
                await Shell.Current.GoToAsync("//UserConsentPage");
            }
        }

        public async Task<bool> CreatePinAsync(Auth auth)
        {

            try
            {
                string pin = GetPin();

                if (!ValidatePin())
                {
                    return false;
                }


                string hashedPin = _pinHasher.Hash(pin);

                auth.UserId = _userId;
                auth.AuthType = "pin";
                auth.SecretHash = hashedPin;

                SQLiteAsyncConnection connection = await _ubuntuDatabaseService.GetDbConnectionAsync();

                int rows = await connection.InsertAsync(auth);

                if (rows != 1)
                {
                    ValidationMessage = "Your pin could not be saved. Please try again.";
                    HasValidatedMessage = true;
                    return false;
                }

                return true;

            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                createPinValidationMessage = "Pin Creation error: " + ex.Message;
                return false;
            }


        }

        public string GetPin()

        {
            return PinDigit1 + PinDigit2 + PinDigit3 + PinDigit4 + PinDigit5 + PinDigit6;
        }
        
        public string ConfirmPin()
        {
            return ConfirmPinDigitEntry1 + ConfirmPinDigitEntry2 +
                ConfirmPinDigitEntry3 + ConfirmPinDigitEntry4 + ConfirmPinDigitEntry5 +
                ConfirmPinDigitEntry6;
        }
       
        public bool ValidatePin()
        {
            
            ValidationMessage = $"Recieved User ID: {_userId}";
            HasValidatedMessage = true;

            string pin = GetPin();
            string confirmPin = ConfirmPin();

            if (!pin.All(char.IsDigit) || !confirmPin.All(char.IsDigit))
            {
                ValidationMessage = "All characters must be numbers. Please try again";
                return false;
            }

            if(pin.Length !=6 || confirmPin.Length != 6)
            {
                ValidationMessage = "please complete all Pin entries";
                HasValidatedMessage = true;
                return false;
                 
            }

            if(pin != confirmPin)
            {
                ValidationMessage = "Pin do not match";
                HasValidatedMessage= true;
                return false;

            }
            ValidationMessage = "";
            HasValidatedMessage = false;

            return true;
        }

        void IQueryAttributable.ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.TryGetValue("UserId", out object value))
            {
                _userId = Convert.ToInt32(value);
            }
        }
    }
}


using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Ubuntu_Intelli_Compass.Services;
using Ubuntu_Intelli_Compass.Services.Interfaces;
using Microsoft.Maui.Controls;
using Ubuntu_Intelli_Compass.Models;
using SQLite;

namespace Ubuntu_Intelli_Compass.ViewModels
{
    public partial class CreatePinViewModel : ObservableObject, IQueryAttributable
    {
        private readonly UbuntuDatabaseService _ubuntuDatabaseService;
        private readonly IPinHasher _pinHasher;

        private int _userId;
        private string _firstName = "";

        [ObservableProperty]
        private string createPinValidationMessage = "";

        [ObservableProperty]
        private string validationMessage = "";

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

        // Confirm PIN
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

        public CreatePinViewModel(UbuntuDatabaseService ubuntuDatabaseService,IPinHasher pinHasher)
        {
            _ubuntuDatabaseService = ubuntuDatabaseService;
            _pinHasher = pinHasher;
        }

        
            public void ApplyQueryAttributes(IDictionary<string, object> query)
            {
                if (query.TryGetValue("UserId", out object userId))
                {
                    _userId = Convert.ToInt32(userId);
                }

                if (query.TryGetValue("FirstName", out object firstName))
                {
                    _firstName = firstName?.ToString() ?? "";
                }

                System.Diagnostics.Debug.WriteLine($"CREATE PIN - Current User ID: {_userId}");

                System.Diagnostics.Debug.WriteLine( $"CREATE PIN - First Name: {_firstName}");
            }

        [RelayCommand]
        private async Task CreatePinButtonAsync()
        {
            if (_userId <= 0)
            {
                ValidationMessage = "User information is missing.";
                HasValidatedMessage = true;
                return;
            }

            Auth auth = new Auth();

            bool isCreated = await CreatePinAsync(auth);

            if (isCreated)
            {
                
                await Shell.Current.GoToAsync( $"//LoginPage?UserId={_userId}&FirstName={Uri.EscapeDataString(_firstName)}");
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

                SQLiteAsyncConnection connection =await _ubuntuDatabaseService.GetDbConnectionAsync();

                int rows = await connection.InsertAsync(auth);

                if (rows != 1)
                {
                    ValidationMessage ="Your PIN could not be saved. Please try again.";

                    HasValidatedMessage = true;
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);

                CreatePinValidationMessage ="PIN Creation error: " + ex.Message;

                HasValidatedMessage = true;
                return false;
            }
        }

        
        public string GetPin()
        {
            return PinDigit1 + PinDigit2 + PinDigit3 +
                   PinDigit4 + PinDigit5 + PinDigit6;
        }

        
        public string ConfirmPin()
        {
            return ConfirmPinDigitEntry1 +
                   ConfirmPinDigitEntry2 +
                   ConfirmPinDigitEntry3 +
                   ConfirmPinDigitEntry4 +
                   ConfirmPinDigitEntry5 +
                   ConfirmPinDigitEntry6;
        }

      
        public bool ValidatePin()
        {
            System.Diagnostics.Debug.WriteLine( $"Validating PIN for User ID: {_userId}");

            string pin = GetPin();
            string confirmPin = ConfirmPin();

            if (pin.Length != 6 || confirmPin.Length != 6)
            {
                ValidationMessage ="Please complete all PIN entries.";

                HasValidatedMessage = true;
                return false;
            }

            if (!pin.All(char.IsDigit) ||!confirmPin.All(char.IsDigit))
            {
                ValidationMessage ="All characters must be numbers. Please try again.";

                HasValidatedMessage = true;
                return false;
            }

            if (pin != confirmPin)
            {
                ValidationMessage = "PINs do not match.";

                HasValidatedMessage = true;
                return false;
            }

            ValidationMessage = "";
            HasValidatedMessage = false;

            return true;
        }
    }
}

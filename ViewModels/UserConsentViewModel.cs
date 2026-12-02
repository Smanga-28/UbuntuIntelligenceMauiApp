
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SQLite;
using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;
using Ubuntu_Intelli_Compass.Models;
using Ubuntu_Intelli_Compass.Services;

namespace Ubuntu_Intelli_Compass.ViewModels
{
    public partial class UserConsentViewModel : ObservableObject, IQueryAttributable
    {
        [ObservableProperty]
        private bool isConsentGiven;

        [ObservableProperty]
        private bool isLearnMoreVisible;

        [ObservableProperty]
        private string validationMessage = "";

        [ObservableProperty]
        private bool hasValidationMessage;

        private string _firstName = "";
        private int _userID;

        private readonly UbuntuDatabaseService _ubuntuDatabaseService;

        public UserConsentViewModel(UbuntuDatabaseService ubuntuDatabaseService)
        {
            _ubuntuDatabaseService = ubuntuDatabaseService;
        }

        
        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.TryGetValue("FirstName", out object firstName))
            {
                _firstName = firstName?.ToString() ?? "";
            }

            if (query.TryGetValue("UserId", out object userId))
            {
                _userID = Convert.ToInt32(userId);
            }

            System.Diagnostics.Debug.WriteLine( $"Consent UserID: {_userID}");

            System.Diagnostics.Debug.WriteLine($"Consent FirstName: {_firstName}");
        }
       
        
        [RelayCommand]
        public async Task AgreeBtnClicked()
        
        {
            
            if (!IsConsentGiven)
            {
                ValidationMessage ="Please provide your consent before continuing.";

                HasValidationMessage = true;
                return;
            }

            
            if (_userID <= 0)
            {
                ValidationMessage="User information is missing. Please try again.";

                HasValidationMessage = true;
                return;
            }

            
            Consent consent = new Consent();

            
            bool isSaved = await InsertUserConsent(consent);

            if (isSaved)
            {
                ValidationMessage = "";
                HasValidationMessage = false;

                await Shell.Current.GoToAsync("//MainPage");
            }
            else
            {
                ValidationMessage ="Failed to record consent. Please try again.";

                HasValidationMessage = true;
            }
        }

        
        private async Task<bool> InsertUserConsent(Consent consent)
        {
            try
            {
                consent.UserID = _userID;

                consent.Purpose =$"{_firstName} consent for data collection and usage.";

                consent.ConsentStatus = "Granted";

                consent.GrantedAt = DateTime.UtcNow;

                consent.WithdrawnAt = DateTime.UtcNow;

                SQLiteAsyncConnection connection =await _ubuntuDatabaseService.GetDbConnectionAsync();


                var existingConsent = await connection.Table<Consent>().Where(u => u.UserID == _userID).FirstOrDefaultAsync();

                if (existingConsent == null)
                {
                   
                    int rowsInserted =await connection.InsertAsync(consent);

                    return rowsInserted > 0;
                }
                else
                {
                    existingConsent.Purpose = consent.Purpose;

                    existingConsent.ConsentStatus = "Granted";

                    existingConsent.GrantedAt = DateTime.UtcNow;

                    existingConsent.WithdrawnAt = DateTime.UtcNow;

                    int rowsUpdated =await connection.UpdateAsync(existingConsent);

                    return rowsUpdated > 0;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine( $"Consent database error: {ex}");

                return false;
            }
            
        }
    }
}

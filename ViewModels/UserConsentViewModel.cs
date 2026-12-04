using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SQLite;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Ubuntu_Intelli_Compass.Models;
using Ubuntu_Intelli_Compass.Services;
using Ubuntu_Intelli_Compass.Views;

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

        
        partial void OnValidationMessageChanged(string value)=> HasValidationMessage = !string.IsNullOrWhiteSpace(value);

        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.TryGetValue("FirstName", out object? firstName))
            {
                _firstName = firstName?.ToString() ?? "";
            }

            if (query.TryGetValue("UserId", out object? userId))
            {
                _userID = Convert.ToInt32(userId);
            }

            System.Diagnostics.Debug.WriteLine($"Consent UserID: {_userID}");
            System.Diagnostics.Debug.WriteLine($"Consent FirstName: {_firstName}");
        }

        [RelayCommand]
        public async Task AgreeBtnClicked(User user)
        {
            System.Diagnostics.Debug.WriteLine("AgreeBtnClicked fired");

            if (!IsConsentGiven)
            {
                ValidationMessage = "Please provide your consent before continuing.";
                return;
            }

            if (_userID <= 0)
            {
                ValidationMessage = "User information is missing. Please try again.";
                return;
            }

            try
            {
                await SaveConsentAsync();

                ValidationMessage = "";
                await Shell.Current.GoToAsync($"{nameof(ConnectAccountPage)}?UserId={user.UserId}&FirstName={Uri.EscapeDataString(user.FirstName)}");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Consent error: {ex}");
                ValidationMessage = ex.InnerException?.Message ?? ex.Message;
            }
        }

        private async Task SaveConsentAsync()
        {
            SQLiteAsyncConnection connection = await _ubuntuDatabaseService.GetDbConnectionAsync();

            
            string? schema = await connection.ExecuteScalarAsync<string>("SELECT sql FROM sqlite_master WHERE name = 'CONSENT_RECORDS'");
            System.Diagnostics.Debug.WriteLine($"CONSENT_RECORDS schema: {schema}");

            Consent? existing = await connection.Table<Consent>()
                .Where(c => c.UserID == _userID)
                .FirstOrDefaultAsync();

            string purpose = $"{_firstName} consent for data collection and usage.";

            if (existing == null)
            {
                await connection.InsertAsync(new Consent
                {
                    UserID = _userID,
                    Purpose = purpose,
                    ConsentStatus = "granted",
                    GrantedAt = DateTime.UtcNow,
                    WithdrawnAt = null
                });
            }
            else
            {
                existing.Purpose = purpose;
                existing.ConsentStatus = "granted";
                existing.GrantedAt = DateTime.UtcNow;
                existing.WithdrawnAt = null;
                await connection.UpdateAsync(existing);
            }
        }
    }
}

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SQLite;
using System.Net.NetworkInformation;
using Ubuntu_Intelli_Compass.Models;
using Ubuntu_Intelli_Compass.Services;
using Ubuntu_Intelli_Compass.Services.Interfaces;

namespace Ubuntu_Intelli_Compass.ViewModels;

public partial class LoginViewModel : ObservableObject
{
    private readonly UbuntuDatabaseService _ubuntuDatabaseService;
    private readonly IPinHasher _pinHasher;

    [ObservableProperty]
    private string pin = "";

    [ObservableProperty]
    private string validationMessage = "";

    [ObservableProperty]
    private bool hasValidationMessage;

    [ObservableProperty]
    private bool isLoading;

    public LoginViewModel( UbuntuDatabaseService ubuntuDatabaseService, IPinHasher pinHasher)
    {
        _ubuntuDatabaseService = ubuntuDatabaseService;
        _pinHasher = pinHasher;
    }
    [RelayCommand]
    public async Task GoToRegister()
    {
        await Shell.Current.GoToAsync("//RegisterPage");
    }

    [RelayCommand]
    private async Task LoginAsync()
    {
        try
        {
            ValidationMessage = "";
            HasValidationMessage = false;

           
            if (string.IsNullOrWhiteSpace(Pin) || Pin.Length != 6 ||!Pin.All(char.IsDigit))
            {
                ShowMessage("Please enter your 6-digit PIN.");
                return;
            }

            IsLoading = true;

            
            SQLiteAsyncConnection connection =await _ubuntuDatabaseService.GetDbConnectionAsync();

           
            var authRecords = await connection.Table<Auth>().Where(a => a.AuthType == "pin").ToListAsync();

            string enteredPinHash = _pinHasher.Hash(Pin);

           
            Auth matchingAuth = authRecords.FirstOrDefault( a => a.SecretHash == enteredPinHash);

            if (matchingAuth == null)
            {
                ShowMessage("Incorrect PIN. Please try again.");
                return;
            }

            User user = await connection.Table<User>().Where(u => u.UserId == matchingAuth.UserId).FirstOrDefaultAsync();

            if (user == null)
            {
                ShowMessage("User account not found.");
                return;
            }

            
            Consent consent = await connection.Table<Consent>().Where(c => c.UserID == user.UserId &&c.ConsentStatus == "Granted").FirstOrDefaultAsync();

           
            Pin = "";

            
            if (consent == null)
            {
                await Shell.Current.GoToAsync($"UserConsentPage?UserId={user.UserId}&FirstName={Uri.EscapeDataString(user.FirstName)}");
            }
            else
            {
                await Shell.Current.GoToAsync("//MainPage");
            }
        }
        catch (Exception ex)
        {
            ShowMessage($"Login failed: {ex.Message}");
        }
        finally
        {
            IsLoading = false;
        }
    }

    private void ShowMessage(string message)
    {
        ValidationMessage = message;
        HasValidationMessage = true;
    }
}

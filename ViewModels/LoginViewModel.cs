 using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SQLite;
using Ubuntu_Intelli_Compass.Models;
using Ubuntu_Intelli_Compass.Services;
using Ubuntu_Intelli_Compass.Services.Interfaces;
using Ubuntu_Intelli_Compass.Views;

namespace Ubuntu_Intelli_Compass.ViewModels;

public partial class LoginViewModel : ObservableObject
{
    private readonly UbuntuDatabaseService _ubuntuDatabaseService;
    private readonly IPinHasher _pinHasher;

    [ObservableProperty] 
    private string identifier = "";

    [ObservableProperty] 
    private string pin = "";

    [ObservableProperty] 
    private string validationMessage = "";

    [ObservableProperty] 
    private bool hasValidationMessage;

    [ObservableProperty]
    private bool isLoading;

    [ObservableProperty]
    private bool isPassword = true;

    [ObservableProperty]
    private bool keepMeSignedIn;

    
    partial void OnValidationMessageChanged(string value) => HasValidationMessage = !string.IsNullOrWhiteSpace(value);

    public LoginViewModel(UbuntuDatabaseService ubuntuDatabaseService, IPinHasher pinHasher)
    {
        _ubuntuDatabaseService = ubuntuDatabaseService;
        _pinHasher = pinHasher;
    }

    [RelayCommand]
    private void TogglePasswordVisibility() => IsPassword = !IsPassword;

    [RelayCommand]
    private async Task ForgotPin() => await Task.CompletedTask; 

    [RelayCommand]
    private async Task GoToRegister() => await Shell.Current.GoToAsync("//RegisterPage");

    [RelayCommand]
    private async Task LoginAsync()
    {
        System.Diagnostics.Debug.WriteLine("LoginAsync fired");

        if (IsLoading) return;

        try
        {
            ValidationMessage = "";

            string email = (Identifier ?? "").Trim().ToLowerInvariant();   

            if (string.IsNullOrWhiteSpace(email))
            {
                ValidationMessage = "Please enter your email address.";
                return;
            }

            if (string.IsNullOrWhiteSpace(Pin) || Pin.Length != 6 || !Pin.All(char.IsDigit))
            {
                ValidationMessage = "Please enter your 6-digit PIN.";
                return;
            }

            IsLoading = true;

            SQLiteAsyncConnection connection = await _ubuntuDatabaseService.GetDbConnectionAsync();

            User? user = await VerifyPinAsync(connection, email, Pin);

            if (user == null)
            {
                ValidationMessage = "Incorrect credentials. Please try again.";
                return;
            }

            Pin = "";

            await NavigateAfterLoginAsync(connection, user);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Login error: {ex}");
            ValidationMessage = $"Login failed: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task<User?> VerifyPinAsync(SQLiteAsyncConnection connection, string email, string pin)
    {
        User? user = await connection.Table<User>().Where(u => u.Email == email).FirstOrDefaultAsync();

        System.Diagnostics.Debug.WriteLine($"User found: {user != null}");
        if (user == null) return null;

        Auth? auth = await connection.Table<Auth>().Where(a => a.UserId == user.UserId && a.AuthType == "pin").FirstOrDefaultAsync();

        System.Diagnostics.Debug.WriteLine($"Auth found: {auth != null}");
        if (auth == null) return null;

        bool ok = _pinHasher.Verify(pin, auth.SecretHash);

        System.Diagnostics.Debug.WriteLine($"PIN verified: {ok}");

        if (!ok) return null;

        auth.LastUsedAt = DateTime.UtcNow;
        await connection.UpdateAsync(auth);

        return user;
    }

    private async Task NavigateAfterLoginAsync(SQLiteAsyncConnection connection, User user)
    {
        Consent? consent = await connection.Table<Consent>().Where(c => c.UserID == user.UserId && c.ConsentStatus == "granted").FirstOrDefaultAsync();

        if (consent == null)
        {
            await Shell.Current.GoToAsync($"//UserConsentPage?UserId={user.UserId}&FirstName={Uri.EscapeDataString(user.FirstName)}");
        }
        else
        {
            await Shell.Current.GoToAsync($"{nameof(ConnectAccountPage)}?UserId={user.UserId}&FirstName={Uri.EscapeDataString(user.FirstName)}");
        }
    }
  
}
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Ubuntu_Intelli_Compass.Models;
using Ubuntu_Intelli_Compass.Services.Interfaces;
using Ubuntu_Intelli_Compass.Views;

namespace Ubuntu_Intelli_Compass.ViewModels
{
    public partial class ConnectAccountViewModel : ObservableObject, IQueryAttributable
    {
        private readonly IFilePickerService _filePickerService;
        private readonly ICsvImportService _csvImportService;

        private int _userId;
        private int _accountId;                    // 0 means: use the user's first account
        private string _firstName = "";
        private bool _openedFromDashboard;

        // This text appears on the page when something goes wrong.
        [ObservableProperty]
        private string validationMessage = "";

        public ConnectAccountViewModel(IFilePickerService filePickerService, ICsvImportService csvImportService)
        {
            _filePickerService = filePickerService;
            _csvImportService = csvImportService;
        }

        // Reads the values sent to this page when we navigated here.
        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.TryGetValue("UserId", out object? userId))
            {
                _userId = Convert.ToInt32(userId);
            }

            if (query.TryGetValue("AccountId", out object? accountId))
            {
                _accountId = Convert.ToInt32(accountId);
            }

            if (query.TryGetValue("FirstName", out object? firstName))
            {
                _firstName = firstName?.ToString() ?? "";
            }

            if (query.TryGetValue("From", out object? from))
            {
                _openedFromDashboard = from?.ToString() == "Dashboard";
            }
        }

        [RelayCommand]
        public async Task ImportCsvAsync()
        {
            try
            {
                ValidationMessage = "";

                // 1. Let the person pick a file.
                FileResult? fileResult = await _filePickerService.PickFileAsync();

                if (fileResult is null)
                {
                    return;   // they cancelled
                }

                // 2. Save it to the database.
                CsvImports csvImports = await _csvImportService.ImportCsvAsyncValidation(fileResult, _userId, _accountId);

                // 3. Tell them it worked.
                string message = $"{csvImports.ImportedRows} transactions imported from {csvImports.OriginalFileName}.";

                if (csvImports.RejectedRows > 0)
                {
                    message += $"\n{csvImports.RejectedRows} lines could not be read and were skipped.";
                }

                await Shell.Current.DisplayAlertAsync("Import successful", message, "OK");

                // 4. Show the dashboard.
                if (_openedFromDashboard)
                {
                    await Shell.Current.GoToAsync("..");   // go back to the dashboard we came from
                }
                else
                {
                    await Shell.Current.GoToAsync($"{nameof(DashboardPage)}?UserId={_userId}&FirstName={Uri.EscapeDataString(_firstName)}");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                ValidationMessage = "File import error: " + ex.Message;
            }
        }
    }
}
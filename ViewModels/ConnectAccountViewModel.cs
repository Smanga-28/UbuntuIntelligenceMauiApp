using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Text;
using Ubuntu_Intelli_Compass.Models;
using Ubuntu_Intelli_Compass.Services.Interfaces;

namespace Ubuntu_Intelli_Compass.ViewModels
{
    public partial class ConnectAccountViewModel : ObservableObject, IQueryAttributable
    {
        private readonly IFilePickerService _filePickerService;
        private readonly ICsvImportService _csvImportService;

        private int _userId;
        private int _accountId;

        [ObservableProperty]
        private string validationMessage = "";

        public ConnectAccountViewModel(IFilePickerService filePickerService, ICsvImportService csvImportService)
        {
            _filePickerService = filePickerService;
            _csvImportService = csvImportService;
        }

        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.TryGetValue("UserId", out object userId))
            {
                _userId = Convert.ToInt32(userId);
            }

            if (query.TryGetValue("AccountId", out object accountId))
            {
                _accountId = Convert.ToInt32(accountId);
            }
        }

        [RelayCommand]
        public async Task ImportCsvAsync()
        {
            try
            {
                ValidationMessage = "";

                var fileResult = await _filePickerService.PickFileAsync();

                if (fileResult is null)
                {
                    return;
                }

                CsvImports csvImports = await _csvImportService.ImportCsvAsyncValidation(fileResult, _userId, _accountId);

                await Shell.Current.DisplayAlertAsync("Import successful", $"{csvImports.OriginalFileName} has been imported.", "OK");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);

                ValidationMessage = "File import error: " + ex.Message;
            }
        }
    }
}

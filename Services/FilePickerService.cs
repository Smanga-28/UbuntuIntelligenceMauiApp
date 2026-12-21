using System;
using System.Collections.Generic;
using System.Text;
using Ubuntu_Intelli_Compass.Services.Interfaces;

namespace Ubuntu_Intelli_Compass.Services
{
    public class FilePickerService : IFilePickerService
    {
        private static readonly FilePickerFileType CsvFileTypes = new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>>
        {
            { DevicePlatform.Android, new[] {"text/csv", "application/csv"} },
            { DevicePlatform.iOS, new[] {"public.comma-separated-values-text"} },
            { DevicePlatform.MacCatalyst, new[] {"public.comma-separated-values-text" } },
            { DevicePlatform.WinUI, new[] {".csv"} }
        });

        

        public async Task<FileResult?> PickFileAsync()
        {
            try
            {
                PickOptions options = new PickOptions();
                options.PickerTitle = "Choose CSV file to upload";
                options.FileTypes = CsvFileTypes;

                FileResult? fileResult = await FilePicker.Default.PickAsync(options);

                return fileResult;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                return null;
            }
        }
    }
}

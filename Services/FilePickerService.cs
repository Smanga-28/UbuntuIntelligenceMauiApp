using Ubuntu_Intelli_Compass.Services.Interfaces;

namespace Ubuntu_Intelli_Compass.Services
{
    public class FilePickerService : IFilePickerService
    {
        // Android decides which files are selectable by their "MIME type".
        // CSV files can have several different ones, so we allow all of these.
        // (The import code still checks that the file name ends in .csv.)
        private static readonly FilePickerFileType CsvFileTypes = new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>>
        {
            { DevicePlatform.Android, new[]
                {
                    "text/csv",
                    "text/comma-separated-values",
                    "application/csv",
                    "application/vnd.ms-excel",
                    "text/plain",
                    "application/octet-stream"
                }
            },
            { DevicePlatform.iOS, new[] { "public.comma-separated-values-text" } },
            { DevicePlatform.MacCatalyst, new[] { "public.comma-separated-values-text" } },
            { DevicePlatform.WinUI, new[] { ".csv" } }
        });

        public async Task<FileResult?> PickFileAsync()
        {
            PickOptions options = new PickOptions();
            options.PickerTitle = "Choose CSV file to upload";
            options.FileTypes = CsvFileTypes;

            // No try/catch here on purpose: if something goes wrong, the view model
            // catches it and shows the message on the screen.
            return await FilePicker.Default.PickAsync(options);
        }
    }
}
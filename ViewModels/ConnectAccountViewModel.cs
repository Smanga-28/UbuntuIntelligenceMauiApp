using System;
using System.Collections.Generic;
using System.Text;

namespace Ubuntu_Intelli_Compass.ViewModels
{
    public class ConnectAccountViewModel
    {
        private readonly IFilePicker _filePicker;
        private FilePickerFileType customFileType;

        public ConnectAccountViewModel(IFilePicker filePicker)
        {
            _filePicker = filePicker;
        }

        public async Task SelectDocument()
        {
            var options = new PickOptions
            {
                PickerTitle = "Select a CSV file",
                FileTypes = customFileType
            };

            var pickedFile = await _filePicker.PickAsync(options);

            if (pickedFile != null)
            {
                if (pickedFile.FileName.EndsWith("csv", StringComparison.OrdinalIgnoreCase))
                {
                    using var stream = await pickedFile.OpenReadAsync();
                }
            }
        }
    }
}

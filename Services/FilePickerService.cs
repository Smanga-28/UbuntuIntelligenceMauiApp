using System;
using System.Collections.Generic;
using System.Text;
using Ubuntu_Intelli_Compass.Services.Interfaces;

namespace Ubuntu_Intelli_Compass.Services
{
    public class FilePickerService : IFilePicker
    {
        public async Task<FileResult?> PickAsync(PickOptions? options = null)
        {
            try
            {
                return await FilePicker.Default.PickAsync(options);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error picking file: {ex.Message}");
                return null;
            }
        }

        public Task<IEnumerable<FileResult?>> PickMultipleAsync(PickOptions? options = null)
        {
            throw new NotImplementedException();
        }
    }
}

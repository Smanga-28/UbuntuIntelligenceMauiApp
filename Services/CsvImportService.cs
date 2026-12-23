using CommunityToolkit.Mvvm.ComponentModel;
using SQLite;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Ubuntu_Intelli_Compass.Models;
using Ubuntu_Intelli_Compass.Services.Interfaces;

namespace Ubuntu_Intelli_Compass.Services
{
    public partial class CsvImportService : ICsvImportService
    {
        private readonly UbuntuDatabaseService _ubuntuDatabaseService;
        public CsvImportService(UbuntuDatabaseService ubuntuDatabaseService)
        {
            _ubuntuDatabaseService = ubuntuDatabaseService;
        }

        public async Task<CsvImports> ImportCsvAsyncValidation(FileResult? fileResult, int userID, int accountID)
        {
            if (fileResult is null)
            {
                throw new InvalidOperationException("No file result found");
            }

            string extension = Path.GetExtension(fileResult.FileName);

            if (!extension.Equals(".csv", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("Please select a CSV file");
            }

            using var stream = await fileResult.OpenReadAsync();

            string fileHash = await FileHasherAsync(stream);

            CsvImports csvImports = new CsvImports();
            csvImports.UserID = userID;
            csvImports.AccountID = accountID;
            csvImports.OriginalFileName = fileResult.FileName;
            csvImports.FileHash = fileHash;
            csvImports.ImportedStatus = "pending";

            SQLiteAsyncConnection connection = await _ubuntuDatabaseService.GetDbConnectionAsync();

            var existingImportedFile = await connection.Table<CsvImports>().FirstOrDefaultAsync(x => x.UserID == userID && x.AccountID == accountID && x.FileHash == fileHash);

            if (existingImportedFile != null)
            {
                throw new InvalidOperationException("File already exists");
            }

            Stream csvStream = stream;
            bool openedSecondStream = false;

            if (stream.CanSeek)
            {
                stream.Position = 0;
            }
            else
            {
                csvStream = await fileResult.OpenReadAsync();
                openedSecondStream = true;
            }

            string storageDirectory = FileSystem.Current.AppDataDirectory;

            string localFileName = $"{Guid.NewGuid()}{extension}";

            string localFilePath = Path.Combine(storageDirectory, localFileName);

            using (FileStream destinationStream = File.Create(localFilePath))
            {
                await csvStream.CopyToAsync(destinationStream);
            }

            if (openedSecondStream)
            {
                await csvStream.DisposeAsync();
            }

            int rows = await connection.InsertAsync(csvImports);

            if (rows != 1)
            {
                throw new InvalidOperationException("Could not insert file. Please try again.");
            }

            return csvImports;
        }
        public async Task<string> FileHasherAsync(Stream stream)
        {
            byte[] hash = await SHA256.HashDataAsync(stream);

            return Convert.ToHexString(hash);
        }

        
    }
}

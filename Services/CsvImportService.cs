using System;
using System.Collections.Generic;
using System.Text;
using Ubuntu_Intelli_Compass.Models;
using Ubuntu_Intelli_Compass.Services.Interfaces;

namespace Ubuntu_Intelli_Compass.Services
{
    public class CsvImportService : ICsvImportService
    {
        public Task<CsvImports> ImportCsvAsync(FileResult? fileResult, int userID, int accountID)
        {
            throw new NotImplementedException();
        }
    }
}

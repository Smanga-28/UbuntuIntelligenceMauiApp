using System;
using System.Collections.Generic;
using System.Text;
using Ubuntu_Intelli_Compass.Models;

namespace Ubuntu_Intelli_Compass.Services.Interfaces
{
    public interface ICsvImportService
    {
        Task<CsvImports> ImportCsvAsync(FileResult? fileResult, int userID, int accountID);
    }
}

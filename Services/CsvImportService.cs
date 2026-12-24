using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using SQLite;
using Ubuntu_Intelli_Compass.Models;
using Ubuntu_Intelli_Compass.Services.Interfaces;

namespace Ubuntu_Intelli_Compass.Services
{
    public class CsvImportService : ICsvImportService
    {
        private readonly UbuntuDatabaseService _ubuntuDatabaseService;

        public CsvImportService(UbuntuDatabaseService ubuntuDatabaseService)
        {
            _ubuntuDatabaseService = ubuntuDatabaseService;
        }

        public async Task<CsvImports> ImportCsvAsyncValidation(FileResult? fileResult, int userID, int accountID)
        {
            // STEP 1: check that we really have a CSV file.
            if (fileResult is null)
            {
                throw new InvalidOperationException("No file selected.");
            }

            string extension = Path.GetExtension(fileResult.FileName);
            if (!extension.Equals(".csv", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("Please select a CSV file.");
            }

            // STEP 2: read all the text inside the file.
            string text;
            using (Stream stream = await fileResult.OpenReadAsync())
            using (StreamReader reader = new StreamReader(stream))
            {
                text = await reader.ReadToEndAsync();
            }

            // STEP 3: make a "fingerprint" of the file, so the same file can't be imported twice.
            string fileHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text)));

            // STEP 4: turn the text into a list of transactions (see CsvHelper.ReadRows).
            List<CsvRow> rows = CsvHelper.ReadRows(text, out int skippedRows);

            if (rows.Count == 0)
            {
                throw new InvalidOperationException("No transactions found. The file needs Date, Description and Amount columns.");
            }

            // STEP 5: describe this upload for the CSV_IMPORTS table.
            CsvImports import = new CsvImports();
            import.UserID = userID;
            import.OriginalFileName = fileResult.FileName;
            import.FileHash = fileHash;
            import.ImportedRows = rows.Count;
            import.RejectedRows = skippedRows;
            import.ImportedStatus = skippedRows == 0 ? "completed" : "partial";
            import.ImportedAt = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);

          
            // Everything inside the { } below is saved together: if anything goes wrong,
            // nothing is saved at all, so you never get half an import.
            SQLiteAsyncConnection connection = await _ubuntuDatabaseService.GetDbConnectionAsync();

            await connection.RunInTransactionAsync(db =>
            {
                // 6a. Find this user's account. If they have none yet, create one.
                FinancialAccount? account;

                if (accountID > 0)
                {
                    account = db.Table<FinancialAccount>()
                                .Where(a => a.AccountID == accountID && a.UserID == userID)
                                .FirstOrDefault();
                }
                else
                {
                    account = db.Table<FinancialAccount>()
                                .Where(a => a.UserID == userID)
                                .FirstOrDefault();
                }

                if (account == null)
                {
                    account = new FinancialAccount();
                    account.UserID = userID;
                    account.BankName = "CSV Upload";
                    db.Insert(account);
                }

                // 6b. Stop if this exact file was imported before.
                int sameFileCount = db.ExecuteScalar<int>(
                    "SELECT COUNT(*) FROM CSV_IMPORTS WHERE account_id = ? AND file_hash = ?",
                    account.AccountID, fileHash);

                if (sameFileCount > 0)
                {
                    throw new InvalidOperationException("This file has already been imported.");
                }

                // 6c. Make sure the categories exist (INSERT OR IGNORE skips ones already there).
                string[] expenseCategories =
                {
                    "Housing", "Transport", "Food & Groceries", "Lifestyle", "Utilities & Airtime",
                    "Health", "Insurance", "Education", "Bank Fees", "Other"
                };

                foreach (string name in expenseCategories)
                {
                    db.Execute("INSERT OR IGNORE INTO TRANSACTION_CATEGORIES (category_name, category_type) VALUES (?, 'expense')", name);
                }

                db.Execute("INSERT OR IGNORE INTO TRANSACTION_CATEGORIES (category_name, category_type) VALUES ('Salary', 'income')");
                db.Execute("INSERT OR IGNORE INTO TRANSACTION_CATEGORIES (category_name, category_type) VALUES ('Other Income', 'income')");
                db.Execute("INSERT OR IGNORE INTO TRANSACTION_CATEGORIES (category_name, category_type) VALUES ('Transfers', 'transfer')");

                // 6d. Save the CSV_IMPORTS row (this gives import.ImportID its number).
                import.AccountID = account.AccountID;
                db.Insert(import);

                // 6e. Save one TRANSACTIONS row for every line of the file.
                foreach (CsvRow row in rows)
                {
                    // Look up the id number of this row's category (if it has one).
                    int? categoryId = null;

                    if (row.CategoryName != "")
                    {
                        int id = db.ExecuteScalar<int>(
                            "SELECT category_id FROM TRANSACTION_CATEGORIES WHERE category_name = ?", row.CategoryName);

                        if (id > 0)
                        {
                            categoryId = id;
                        }
                    }

                    Transactions transaction = new Transactions();
                    transaction.AccountID = account.AccountID;
                    transaction.ImportID = import.ImportID;
                    transaction.CategoryID = categoryId;
                    transaction.TransactionDate = row.Date;
                    transaction.AmountCents = row.AmountCents;
                    transaction.Description = row.Description;
                    transaction.TransactionType = row.TransactionType;
                    transaction.SourceType = "csv";

                    db.Insert(transaction);
                }
            });

            return import;
        }
    }
}
using System.Globalization;
using System.Text;

namespace Ubuntu_Intelli_Compass.Services
{
    // One line of the CSV file, after we have read it.
    public class CsvRow
    {
        public string Date { get; set; } = "";
        public string Description { get; set; } = "";
        public long AmountCents { get; set; }          // R12.50 is stored as 1250, always positive
        public bool IsIncome { get; set; }             // true = money in, false = money out
        public string CategoryName { get; set; } = ""; // "" = uncategorized
        public string TransactionType { get; set; } = "expense";   // income, expense or transfer
    }

    // Small helper methods for reading a bank CSV file.
    public static class CsvHelper
    {
        // The date formats we accept. Add more here if your bank uses another one.
        private static readonly string[] DateFormats =
        {
            "yyyy-MM-dd", "yyyy/MM/dd", "dd/MM/yyyy", "d/M/yyyy", "dd-MM-yyyy", "dd MMM yyyy", "d MMM yyyy"
        };

        // Reads the whole file text and returns one CsvRow per transaction line.
        // skippedRows counts the lines we could not understand.
        public static List<CsvRow> ReadRows(string text, out int skippedRows)
        {
            List<CsvRow> rows = new List<CsvRow>();
            skippedRows = 0;

            string[] lines = text.TrimStart('\uFEFF').Split('\n');
            if (lines.Length < 2)
            {
                return rows;
            }

            // The first line has the column names. Find which column holds what.
            // (If a name is not found we fall back to: 1st = date, 2nd = description, 3rd = amount.)
            List<string> headers = SplitLine(lines[0].Trim());
            int dateColumn = FindColumn(headers, 0, "date", "transaction date", "posting date");
            int descriptionColumn = FindColumn(headers, 1, "description", "details", "narrative");
            int amountColumn = FindColumn(headers, 2, "amount");
            int typeColumn = FindColumn(headers, -1, "type");           // optional: debit / credit
            int categoryColumn = FindColumn(headers, -1, "category");   // optional: the bank's own category
            int statusColumn = FindColumn(headers, -1, "status");       // optional: posted / pending

            for (int i = 1; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (line.Length == 0)
                {
                    continue;                                   // ignore empty lines
                }

                List<string> columns = SplitLine(line);

                // Skip transactions that are not final yet.
                string status = GetColumn(columns, statusColumn).ToLower();
                if (status == "pending" || status == "declined" || status == "failed")
                {
                    skippedRows++;
                    continue;
                }

                if (!TryReadDate(GetColumn(columns, dateColumn), out string isoDate)
                    || !TryReadAmount(GetColumn(columns, amountColumn), out decimal amount)
                    || amount == 0)
                {
                    skippedRows++;
                    continue;
                }

                // Money in or out? Usually the sign of the amount tells us,
                // but if the file has a Type column (debit/credit) we trust that.
                bool isIncome = amount > 0;
                string type = GetColumn(columns, typeColumn).ToLower();
                if (type == "debit") isIncome = false;
                if (type == "credit") isIncome = true;

                string description = GetColumn(columns, descriptionColumn);
                string bankCategory = GetColumn(columns, categoryColumn);

                // Decide the category and the transaction type.
                string categoryName;
                string transactionType = isIncome ? "income" : "expense";

                if (IsOwnTransfer(description))
                {
                    categoryName = "Transfers";             // moving your own money around
                    transactionType = "transfer";
                }
                else if (isIncome)
                {
                    categoryName = GuessCategory(description, true);
                    if (categoryName == "")
                    {
                        categoryName = MapBankCategory(bankCategory, true);
                    }
                }
                else
                {
                    categoryName = MapBankCategory(bankCategory, false);
                    if (categoryName == "")
                    {
                        categoryName = GuessCategory(description, false);
                    }
                }

                CsvRow row = new CsvRow();
                row.Date = isoDate;
                row.Description = description;
                row.IsIncome = isIncome;
                row.AmountCents = (long)Math.Round(Math.Abs(amount) * 100m);
                row.CategoryName = categoryName;
                row.TransactionType = transactionType;
                rows.Add(row);
            }

            return rows;
        }

        // Finds the position of a column by its name in the header line.
        private static int FindColumn(List<string> headers, int fallback, params string[] names)
        {
            for (int i = 0; i < headers.Count; i++)
            {
                string header = headers[i].Trim().ToLower();

                foreach (string name in names)
                {
                    if (header == name)
                    {
                        return i;
                    }
                }
            }

            return fallback;
        }

        // Gets column number "index" from a line, or "" if it does not exist.
        private static string GetColumn(List<string> columns, int index)
        {
            if (index < 0 || index >= columns.Count)
            {
                return "";
            }
            return columns[index].Trim();
        }

        // Moving money between your own accounts (not real spending or income).
        public static bool IsOwnTransfer(string description)
        {
            return ContainsAny(description.ToLower(), "round-up", "savings account", "own account", "internal transfer", "transfer to savings", "transfer from savings");
        }

        // Translates a bank's own category name (like Capitec's "groceries") into ours.
        public static string MapBankCategory(string bankCategory, bool isIncome)
        {
            switch (bankCategory.Trim().ToLower())
            {
                case "groceries":
                case "food": return "Food & Groceries";
                case "transport":
                case "fuel": return "Transport";
                case "utilities":
                case "airtime": return "Utilities & Airtime";
                case "dining":
                case "entertainment":
                case "shopping":
                case "lifestyle": return "Lifestyle";
                case "health":
                case "medical": return "Health";
                case "insurance": return "Insurance";
                case "education": return "Education";
                case "fees":
                case "bank fees": return "Bank Fees";
                case "housing":
                case "rent": return "Housing";
                case "income": return isIncome ? "Other Income" : "";
                default: return "";     // "uncategorized" or anything we don't know
            }
        }

        // Splits one line of the file into columns.
        // Example: 2026-08-01,"Checkers, Durban",-245.50  ->  3 columns
        public static List<string> SplitLine(string line)
        {
            List<string> columns = new List<string>();
            StringBuilder current = new StringBuilder();
            bool insideQuotes = false;

            foreach (char c in line)
            {
                if (c == '"')
                {
                    insideQuotes = !insideQuotes;          // entering or leaving "quotes"
                }
                else if (c == ',' && !insideQuotes)
                {
                    columns.Add(current.ToString().Trim()); // a comma outside quotes ends the column
                    current.Clear();
                }
                else
                {
                    current.Append(c);
                }
            }

            columns.Add(current.ToString().Trim());         // the last column
            return columns;
        }

        // Turns a date like 25/11/2026 into 2026-11-25 (the format the database uses).
        public static bool TryReadDate(string text, out string isoDate)
        {
            isoDate = "";

            if (DateTime.TryParseExact(text.Trim(), DateFormats, CultureInfo.InvariantCulture,
                                       DateTimeStyles.None, out DateTime date))
            {
                isoDate = date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                return true;
            }

            return false;
        }

        // Turns text like "-R 1 234.50" or "12,50" into a number.
        public static bool TryReadAmount(string text, out decimal amount)
        {
            string clean = text.Replace("R", "").Replace(" ", "").Replace("\u00A0", "");

            int lastComma = clean.LastIndexOf(',');
            bool commaIsDecimal = lastComma >= 0
                                  && !clean.Contains(".")
                                  && clean.Length - lastComma - 1 <= 2;   // "12,50" yes, "1,234" no

            if (commaIsDecimal)
                clean = clean.Replace(",", ".");
            else
                clean = clean.Replace(",", "");

            return decimal.TryParse(clean, NumberStyles.Number, CultureInfo.InvariantCulture, out amount);
        }

        // Guesses a category from the description. Returns "" when it has no idea.
        public static string GuessCategory(string description, bool isIncome)
        {
            string text = description.ToLower();

            if (isIncome)
            {
                if (ContainsAny(text, "salary", "payroll", "wages")) return "Salary";
                if (ContainsAny(text, "refund", "reversal", "cashback", "interest")) return "Other Income";
                return "";
            }

            if (ContainsAny(text, "school", "university", "college", "tuition")) return "Education";
            if (ContainsAny(text, "uber eats", "kfc", "nando", "steers", "wimpy", "restaurant", "coffee",
                                  "netflix", "showmax", "spotify", "dstv", "takealot", "mr price")) return "Lifestyle";
            if (ContainsAny(text, "checkers", "shoprite", "pick n pay", "woolworths", "spar ", "boxer", "makro")) return "Food & Groceries";
            if (ContainsAny(text, "engen", "shell", "caltex", "sasol", "petrol", "uber", "bolt", "gautrain", "toll")) return "Transport";
            if (ContainsAny(text, "rent", "mortgage", "home loan", "levy", "municipal", "ethekwini")) return "Housing";
            if (ContainsAny(text, "vodacom", "mtn", "telkom", "cell c", "airtime", "prepaid", "electricity", "eskom", "fibre")) return "Utilities & Airtime";
            if (ContainsAny(text, "clicks", "dischem", "dis-chem", "pharmacy", "doctor", "hospital", "clinic")) return "Health";
            if (ContainsAny(text, "insurance", "assurance", "outsurance", "sanlam", "old mutual")) return "Insurance";
            if (ContainsAny(text, "fee", "bank charge")) return "Bank Fees";
            if (ContainsAny(text, "atm", "cash withdrawal")) return "Other";

            return "";
        }

        // True if the text contains at least one of the words.
        private static bool ContainsAny(string text, params string[] words)
        {
            foreach (string word in words)
            {
                if (text.Contains(word))
                    return true;
            }
            return false;
        }
    }
}
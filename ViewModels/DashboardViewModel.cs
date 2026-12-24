using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SQLite;
using Ubuntu_Intelli_Compass.Models;
using Ubuntu_Intelli_Compass.Services;
using Ubuntu_Intelli_Compass.Views;

namespace Ubuntu_Intelli_Compass.ViewModels
{
    public partial class DashboardViewModel : ObservableObject, IQueryAttributable
    {
        private readonly UbuntuDatabaseService _ubuntuDatabaseService;
        private int _userId;
        private string _firstName = "";

        // This SQL is shared by all the queries below: this user's transactions.
        private const string UserTransactions =
            "FROM TRANSACTIONS t " +
            "JOIN FINANCIAL_ACCOUNTS a ON a.account_id = t.account_id " +
            "LEFT JOIN TRANSACTION_CATEGORIES c ON c.category_id = t.category_id " +
            "WHERE a.user_id = ? ";

        // Text shown on the screen.
        [ObservableProperty]
        private string greeting = "Welcome 👋";
        [ObservableProperty] 
        private bool isEmpty;
        [ObservableProperty] 
        private string totalBalanceText = "R 0.00";
        [ObservableProperty] 
        private string summaryText = "";
        [ObservableProperty] 
        private string incomeText = "R 0.00";
        [ObservableProperty] 
        private string expensesText = "R 0.00";
        [ObservableProperty] 
        private string netSavingsText = "R 0.00";
        [ObservableProperty] 
        private string totalSpentText = "R 0";
        [ObservableProperty] 
        private bool hasUncategorized;
        [ObservableProperty] 
        private string uncategorizedText = "";

        // Lists shown on the screen.
        public ObservableCollection<CategoryItem> Categories { get; } = new();
        public ObservableCollection<RecentItem> RecentTransactions { get; } = new();

        public DashboardViewModel(UbuntuDatabaseService ubuntuDatabaseService)
        {
            _ubuntuDatabaseService = ubuntuDatabaseService;
            Greeting = MakeGreeting();
        }

        // Reads the values sent to this page when we navigated here.
        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.TryGetValue("UserId", out object? userId))
            {
                _userId = Convert.ToInt32(userId);
            }

            if (query.TryGetValue("FirstName", out object? firstName))
            {
                _firstName = firstName?.ToString() ?? "";
            }

            Greeting = MakeGreeting();
        }

        [RelayCommand]
        public async Task LoadAsync()
        {
            if (_userId <= 0)
            {
                IsEmpty = true;
                return;
            }

            try
            {
                SQLiteAsyncConnection connection = await _ubuntuDatabaseService.GetDbConnectionAsync();

                // If we were not given the first name, look it up.
                if (_firstName == "")
                {
                    User? user = await connection.Table<User>().Where(u => u.UserId == _userId).FirstOrDefaultAsync();
                    _firstName = user?.FirstName ?? "";
                    Greeting = MakeGreeting();
                }

                // The big numbers (all amounts are in cents, so R100.00 is 10000).
                long income = await connection.ExecuteScalarAsync<long>(
                    "SELECT COALESCE(SUM(t.amount_cents), 0) " + UserTransactions + "AND t.transaction_type = 'income'", _userId);

                long expenses = await connection.ExecuteScalarAsync<long>(
                    "SELECT COALESCE(SUM(t.amount_cents), 0) " + UserTransactions + "AND t.transaction_type = 'expense'", _userId);

                int count = await connection.ExecuteScalarAsync<int>(
                    "SELECT COUNT(*) " + UserTransactions, _userId);

                int uncategorized = await connection.ExecuteScalarAsync<int>(
                    "SELECT COUNT(*) " + UserTransactions + "AND t.category_id IS NULL AND t.transaction_type = 'expense'", _userId);

                IsEmpty = count == 0;

                TotalBalanceText = Rand(income - expenses);
                SummaryText = $"{count} transactions";
                IncomeText = Rand(income);
                ExpensesText = Rand(expenses);
                NetSavingsText = Rand(income - expenses);
                TotalSpentText = Rand(expenses);
                HasUncategorized = uncategorized > 0;
                UncategorizedText = $"◇  {uncategorized} uncategorized";

                // Spending per category, biggest first.
                List<CategoryTotal> totals = await connection.QueryAsync<CategoryTotal>(
                    "SELECT COALESCE(c.category_name, 'Uncategorized') AS Name, SUM(t.amount_cents) AS Total " +
                    UserTransactions + "AND t.transaction_type = 'expense' GROUP BY Name ORDER BY Total DESC LIMIT 8", _userId);

                Categories.Clear();
                foreach (CategoryTotal item in totals)
                {
                    long percent = expenses > 0 ? (long)Math.Round(item.Total * 100.0 / expenses) : 0;

                    CategoryItem categoryItem = new CategoryItem();
                    categoryItem.Name = item.Name;
                    categoryItem.AmountText = $"{percent}%  {Rand(item.Total)}";
                    categoryItem.DotColor = GetColor(item.Name);
                    Categories.Add(categoryItem);
                }

                // The 5 newest transactions.
                List<RecentRow> recent = await connection.QueryAsync<RecentRow>(
                    "SELECT t.description AS Description, t.transaction_date AS Date, t.amount_cents AS AmountCents, " +
                    "t.transaction_type AS Type, c.category_name AS CategoryName " +
                    UserTransactions + "ORDER BY t.transaction_date DESC, t.transaction_id DESC LIMIT 5", _userId);

                RecentTransactions.Clear();
                foreach (RecentRow row in recent)
                {
                    DateTime date = DateTime.ParseExact(row.Date, "yyyy-MM-dd", CultureInfo.InvariantCulture);
                    string sign = row.Type == "income" ? "+ " : "- ";

                    RecentItem recentItem = new RecentItem();
                    recentItem.Description = row.Description ?? "(no description)";
                    recentItem.SubText = (row.CategoryName ?? "Uncategorized") + " · " + date.ToString("dd MMM yyyy", CultureInfo.InvariantCulture);
                    recentItem.AmountText = sign + Rand(row.AmountCents);
                    RecentTransactions.Add(recentItem);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
            }
        }

        [RelayCommand]
        private async Task UploadCsvAsync()
        {
            await Shell.Current.GoToAsync(
                $"{nameof(ConnectAccountPage)}?UserId={_userId}&FirstName={Uri.EscapeDataString(_firstName)}&From=Dashboard");
        }

        // 123456 cents  ->  "R 1,234.56"
        private static string Rand(long cents)
        {
            string text = "R " + (Math.Abs(cents) / 100m).ToString("N2", CultureInfo.InvariantCulture);

            if (cents < 0)
            {
                return "-" + text;
            }
            return text;
        }

        private string MakeGreeting()
        {
            int hour = DateTime.Now.Hour;
            string part = "evening";

            if (hour < 12) part = "morning";
            else if (hour < 18) part = "afternoon";

            if (_firstName == "")
            {
                return $"Good {part} 👋";
            }
            return $"Good {part}, {_firstName} 👋";
        }

        private static Color GetColor(string categoryName)
        {
            switch (categoryName)
            {
                case "Housing": return Color.FromArgb("#00D9D0");
                case "Transport": return Color.FromArgb("#FFD12B");
                case "Food & Groceries": return Color.FromArgb("#80D8D5");
                case "Lifestyle": return Color.FromArgb("#B77CCB");
                case "Utilities & Airtime": return Color.FromArgb("#4FA3F7");
                case "Health": return Color.FromArgb("#FF8A80");
                case "Insurance": return Color.FromArgb("#9CCC65");
                case "Uncategorized": return Color.FromArgb("#AEBBD0");
                default: return Color.FromArgb("#7895B5");
            }
        }
    }
}
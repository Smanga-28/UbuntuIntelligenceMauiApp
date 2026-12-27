using Microsoft.Maui.Graphics;

namespace Ubuntu_Intelli_Compass.ViewModels
{
    // One row in the "Spending Breakdown" list on the screen.
    public class CategoryItem
    {
        public string Name { get; set; } = "";
        public string AmountText { get; set; } = "";
        public Color DotColor { get; set; } = Colors.Gray;
    }

    // One row in "Recent Transactions" on the screen.
    public class RecentItem
    {
        public string Description { get; set; } = "";
        public string SubText { get; set; } = "";
        public string AmountText { get; set; } = "";
    }

    // The next two are only used to receive results from the database queries.
    public class CategoryTotal
    {
        public string Name { get; set; } = "";
        public long Total { get; set; }
    }

    public class RecentRow
    {
        public string? Description { get; set; }
        public string Date { get; set; } = "";
        public long AmountCents { get; set; }
        public string Type { get; set; } = "";
        public string? CategoryName { get; set; }
    }
}
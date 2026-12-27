using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ubuntu_Intelli_Compass.Models
{
    [Table("FINANCIAL_ACCOUNTS")]
    internal class FinancialAccount
    {

        [PrimaryKey, AutoIncrement, Column("account_id")]
        public int AccountID { get; set; }

        [Column("user_id")]
        public int UserID { get; set; }

        [Column("connection_id")]
        public int? ConnectionID { get; set; }

        [Column("bank_name")]
        public string BankName { get; set; } = string.Empty;

        [Column("account_mask")]
        public string? AccountMask { get; set; }

        [Column("account_type")]
        public string AccountType { get; set; } = "other";

        [Column("currency")]
        public string Currency { get; set; } = "ZAR";

        [Column("account_status")]
        public string AccountStatus { get; set; } = "active";
    }

}


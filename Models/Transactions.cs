using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ubuntu_Intelli_Compass.Models
{
    [Table("TRANSACTIONS")]
    public class Transactions
    {
        [PrimaryKey, AutoIncrement, Column("transaction_id")]
        public int TransactionID { get; set; }
        [Column("account_id")]
        public int AccountID { get; set; }
        [Column("import_id")]
        public int? ImportID { get; set; }
        [Column("category_id")]
        public int? CategoryID { get; set; }
        [Column("external_transaction_ref")]
        public string? ExternalRef { get; set; }
        [Column("dedupe_key")]
        public string? DedupeKey { get; set; }
        [Column("transaction_date")]
        public string TransactionDate { get; set; } = string.Empty;
        [Column("amount_cents")]
        public long AmountCents { get; set; }
        [Column("description")]
        public string? Description { get; set; }
        [Column("transaction_type")]
        public string TransactionType { get; set; } = "expense";
        [Column("source_type")]
        public string SourceType { get; set; } = "csv";

    }
}

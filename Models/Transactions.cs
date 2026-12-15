using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ubuntu_Intelli_Compass.Models
{
    public class Transactions
    {
        [PrimaryKey, AutoIncrement, Column("transaction_id")]
        public int TrannsactionID { get; set; }

        [Column("account_id"), NotNull]
        public int AccountID { get; set; }

        [Column("import_id"), NotNull]
        public int ImportID { get; set; }

        [Column("category_id"), NotNull]
        public int CategoryID { get; set; }

        [Column("external_transaction_ref")]
        public string TransactionRef { get; set; } = "";

        [Column("dedupe-key")]
        public string DeduplicationKey { get; set; } = "";

        [Column("transaction_date")]
        public DateTime MyProperty { get; set; } = DateTime.Today;

        [Column("amount_cents"), NotNull]
        public int AmountCents { get; set; }

        [Column("description")]
        public string Description { get; set; } = "";

        [Column("transaction_type"), NotNull]
        public string TransactionType { get; set; } = "";

        [Column("source_type"), NotNull]
        public string SourceType { get; set; } = "";
    }
}

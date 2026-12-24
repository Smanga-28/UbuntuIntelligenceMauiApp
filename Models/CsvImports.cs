using System;
using System.Collections.Generic;
using System.Text;
using SQLite;

namespace Ubuntu_Intelli_Compass.Models
{
    [Table("CSV_IMPORTS")]
    public class CsvImports
    {
        [PrimaryKey, AutoIncrement, Column("import_id")]
        public int ImportID { get; set; }
        [Column("user_id")]
        public int UserID { get; set; }
        [Column("account_id")]
        public int AccountID { get; set; }
        [Column("original_filename")]
        public string OriginalFileName { get; set; } = string.Empty;
        [Column("file_hash")]
        public string FileHash { get; set; } = string.Empty;
        [Column("imported_rows")]
        public int ImportedRows { get; set; }
        [Column("rejected_rows")]
        public int RejectedRows { get; set; }
        [Column("import_status")]
        public string ImportedStatus { get; set; } = "completed";
        [Column("imported_at")]
        public string ImportedAt { get; set; } = string.Empty;
    }
}

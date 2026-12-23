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

        [Column("user_id"), NotNull]
        public int UserID { get; set; }

        [Column("account_id"), NotNull]
        public int AccountID { get; set; }

        [Column("original_filename"), NotNull]
        public string OriginalFileName { get; set; } = "";

        [Column("file_hash"), NotNull]
        public string FileHash { get; set; } = "";

        [Column("imported_rows"), NotNull]
        public int ImportedRows { get; set; }

        [Column("rejected_rows"), NotNull]
        public int RejectedRows { get; set; }

        [Column("imported_status"), NotNull]
        public string ImportedStatus { get; set; } = "";

        [Column("imported_at"), NotNull]
        public DateTime ImportedAt { get; set; } = DateTime.Now;

        [Column("local_file_path")]
        public string LocalFilePath { get; set; } = "";
    }
}

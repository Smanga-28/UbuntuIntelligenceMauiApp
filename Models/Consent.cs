using System;
using System.Collections.Generic;
using System.Security.Principal;
using System.Text;
using SQLite;

namespace Ubuntu_Intelli_Compass.Models
{
    [Table("CONSENT_RECORDS")]
    public class Consent
    {
        [PrimaryKey, AutoIncrement, Column("consent_id")]
        public int ConsentID { get; set; }

        [Column("user_id"), NotNull]
        public int UserID { get; set; }

        [Column("purpose"), NotNull, MaxLength(255)]
        public string Purpose { get; set; } = "";

        [Column("consent_status"), NotNull, MaxLength(50)]
        public string ConsentStatus { get; set; } = "";

        [Column("granted_at"), NotNull]
        public DateTime GrantedAt { get; set; } = DateTime.UtcNow;

        [Column("withdrawn_at"),NotNull]
        public DateTime WithdrawnAt { get; set; }= DateTime.UtcNow;
    }
}

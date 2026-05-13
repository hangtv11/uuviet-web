using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using UuViet.Enums;

namespace UuViet.Entity.Postgres
{
    [Table("scholarships")]
    public class Scholarships : BaseEntity
    {
        [Column("scholarship_id")]
        public Guid ScholarshipId { get; set; }

        [Required]
        [MaxLength(200)]
        [Column("scholarship_name")]
        public string ScholarshipName { get; set; }

        [MaxLength(200)]
        [Column("provider")]
        public string Provider { get; set; }

        [MaxLength(20)]
        [Column("scholarship_type")]
        public ScholarshipTypeEnum? ScholarshipType { get; set; }

        [Column("amount")]
        public decimal? Amount { get; set; }

        [MaxLength(10)]
        [Column("currency")]
        public string Currency { get; set; } = "TWD";

        [Column("coverage_description")]
        public string CoverageDescription { get; set; }

        [Column("eligibility_criteria")]
        public string EligibilityCriteria { get; set; }

        [Column("application_deadline")]
        public DateTime? ApplicationDeadline { get; set; }

        [Column("required_documents")]
        public string RequiredDocuments { get; set; }

        [Column("duration_months")]
        public int? DurationMonths { get; set; }

        [Column("renewable")]
        public bool Renewable { get; set; }

        [Column("application_process")]
        public string ApplicationProcess { get; set; }

        [Column("contact_info")]
        public string ContactInfo { get; set; }

        [Column("is_active")]
        public bool IsActive { get; set; } = true;
    }
}
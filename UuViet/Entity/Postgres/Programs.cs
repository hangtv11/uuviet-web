using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UuViet.Entity.Postgres
{
    [Table("programs")]
    public class Programs : BaseEntity
    {
        [Column("program_id")]
        public Guid ProgramId { get; set; }

        [Required]
        [Column("university_id")]
        public Guid UniversityId { get; set; }

        [Required]
        [Column("major_id")]
        public Guid MajorId { get; set; }

        [Required]
        [MaxLength(300)]
        [Column("program_name")]
        public string ProgramName { get; set; }

        [MaxLength(20)]
        [Column("degree_level")]
        public string DegreeLevel { get; set; }

        [Column("duration_years")]
        public decimal DurationYears { get; set; }

        [MaxLength(20)]
        [Column("language_instruction")]
        public string LanguageInstruction { get; set; }

        [Column("tuition_fee")]
        public decimal TuitionFee { get; set; }

        [MaxLength(10)]
        [Column("currency")]
        public string Currency { get; set; } = "TWD";

        [Column("entry_requirements")]
        public string EntryRequirements { get; set; }

        [Column("application_deadline")]
        public DateTime? ApplicationDeadline { get; set; }

        [Column("start_date")]
        public DateTime? StartDate { get; set; }

        [Column("total_credits")]
        public int? TotalCredits { get; set; }

        [Column("is_scholarship_available")]
        public bool IsScholarshipAvailable { get; set; }

        [Column("min_gpa")]
        public decimal? MinGpa { get; set; }

        [MaxLength(200)]
        [Column("language_requirement")]
        public string LanguageRequirement { get; set; }

        [Column("is_active")]
        public bool IsActive { get; set; } = true;

        [ForeignKey("UniversityId")]
        public virtual Schools University { get; set; }

        [ForeignKey("MajorId")]
        public virtual Majors Major { get; set; }
    }
}
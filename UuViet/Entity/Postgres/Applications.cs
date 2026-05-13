using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json;

namespace UuViet.Entity.Postgres
{
    [Table("applications")]
    public class Applications : BaseEntity
    {
        [Required]
        [Column("application_id")]
        public Guid ApplicationId { get; set; }

        [Required]
        [Column("user_id")]
        public Guid UserId { get; set; }

        [Required]
        [Column("program_id")]
        public Guid ProgramId { get; set; }

        [Column("scholarship_id")]
        public Guid? ScholarshipId { get; set; }

        [MaxLength(20)]
        [Column("application_status")]
        public string ApplicationStatus { get; set; } = "Draft";

        [Column("submitted_at")]
        public DateTime? SubmittedAt { get; set; }

        [Column("reviewed_at")]
        public DateTime? ReviewedAt { get; set; }

        [Column("decision_date")]
        public DateTime? DecisionDate { get; set; }

        [Column("counselor_id")]
        public Guid? CounselorId { get; set; }

        [Column("personal_statement")]
        public string PersonalStatement { get; set; }

        [Column("academic_background")]
        public string AcademicBackground { get; set; }

        [Column("work_experience")]
        public string WorkExperience { get; set; }

        [Column("language_proficiency")]
        public JsonDocument LanguageProficiency { get; set; }

        [Column("gpa")]
        public decimal? GPA { get; set; }

        [Column("notes")]
        public string Notes { get; set; }

        [Column("admin_notes")]
        public string AdminNotes { get; set; }

        [ForeignKey("UserId")]
        public virtual Users User { get; set; }

        [ForeignKey("ProgramId")]
        public virtual Programs Program { get; set; }

        [ForeignKey("ScholarshipId")]
        public virtual Scholarships Scholarship { get; set; }

        [ForeignKey("CounselorId")]
        public virtual Users Counselor { get; set; }
    }
}
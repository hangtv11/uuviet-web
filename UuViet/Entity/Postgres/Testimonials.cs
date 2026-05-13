using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UuViet.Entity.Postgres
{
    [Table("testimonials")]
    public class Testimonials : BaseEntity
    {
        [Column("testimonial_id")]
        public Guid TestimonialId { get; set; }

        [Required]
        [Column("user_id")]
        public Guid UserId { get; set; }

        [Column("university_id")]
        public Guid? UniversityId { get; set; }

        [Column("program_id")]
        public Guid? ProgramId { get; set; }

        [Column("rating")]
        public int Rating { get; set; }

        [MaxLength(200)]
        [Column("title")]
        public string Title { get; set; }

        [Required]
        [Column("content")]
        public string Content { get; set; }

        [MaxLength(500)]
        [Column("student_photo")]
        public string StudentPhoto { get; set; }

        [Column("graduation_year")]
        public int? GraduationYear { get; set; }

        [MaxLength(200)]
        [Column("current_status")]
        public string CurrentStatus { get; set; }

        [Column("is_featured")]
        public bool IsFeatured { get; set; }

        [Column("is_approved")]
        public bool IsApproved { get; set; }

        [Column("approved_by")]
        public Guid? ApprovedBy { get; set; }

        [Column("approved_at")]
        public DateTime? ApprovedAt { get; set; }

        [ForeignKey("UserId")]
        public virtual Users User { get; set; }

        [ForeignKey("UniversityId")]
        public virtual Schools University { get; set; }

        [ForeignKey("ProgramId")]
        public virtual Programs Program { get; set; }

        [ForeignKey("ApprovedBy")]
        public virtual Users ApprovedByUser { get; set; }
    }
}
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UuViet.Entity.Postgres
{
    [Table("consultations")]
    public class Consultations : BaseEntity
    {
        [Column("consultation_id")]
        public Guid ConsultationId { get; set; }

        [Required]
        [Column("user_id")]
        public Guid UserId { get; set; }

        [Column("counselor_id")]
        public Guid? CounselorId { get; set; }

        [MaxLength(20)]
        [Column("consultation_type")]
        public string ConsultationType { get; set; }

        [Required]
        [MaxLength(200)]
        [Column("subject")]
        public string Subject { get; set; }

        [Required]
        [Column("message")]
        public string Message { get; set; }

        [Column("scheduled_at")]
        public DateTime? ScheduledAt { get; set; }

        [MaxLength(20)]
        [Column("status")]
        public string Status { get; set; } = "Pending";

        [Column("notes")]
        public string Notes { get; set; }

        [Column("rating")]
        public int? Rating { get; set; }

        [Column("feedback")]
        public string Feedback { get; set; }

        [ForeignKey("UserId")]
        public virtual Users User { get; set; }

        [ForeignKey("CounselorId")]
        public virtual Users Counselor { get; set; }
    }
}
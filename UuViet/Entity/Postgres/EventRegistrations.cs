using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UuViet.Entity.Postgres
{
    [Table("event_registrations")]
    public class EventRegistrations : BaseEntity
    {
        [Column("registration_id")]
        public Guid RegistrationId { get; set; }

        [Required]
        [Column("event_id")]
        public Guid EventId { get; set; }

        [Required]
        [Column("user_id")]
        public Guid UserId { get; set; }

        [Column("registration_date")]
        public DateTime RegistrationDate { get; set; }

        [MaxLength(20)]
        [Column("attendance_status")]
        public string AttendanceStatus { get; set; } = "Registered";

        [Column("notes")]
        public string Notes { get; set; }

        [ForeignKey("EventId")]
        public virtual Events Event { get; set; }

        [ForeignKey("UserId")]
        public virtual Users User { get; set; }
    }
}
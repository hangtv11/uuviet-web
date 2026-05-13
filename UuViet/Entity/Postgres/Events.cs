using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UuViet.Entity.Postgres
{
    [Table("events")]
    public class Events : BaseEntity
    {
        [Column("event_id")]
        public Guid EventId { get; set; }

        [Required]
        [MaxLength(200)]
        [Column("event_name")]
        public string EventName { get; set; }

        [Column("description")]
        public string Description { get; set; }

        [MaxLength(50)]
        [Column("event_type")]
        public string EventType { get; set; }

        [Required]
        [Column("start_datetime")]
        public DateTime StartDateTime { get; set; }

        [Required]
        [Column("end_datetime")]
        public DateTime EndDateTime { get; set; }

        [MaxLength(200)]
        [Column("venue")]
        public string Venue { get; set; }

        [Column("address")]
        public string Address { get; set; }

        [MaxLength(500)]
        [Column("online_link")]
        public string OnlineLink { get; set; }

        [Column("max_participants")]
        public int? MaxParticipants { get; set; }

        [Column("current_participants")]
        public int CurrentParticipants { get; set; }

        [Column("registration_deadline")]
        public DateTime? RegistrationDeadline { get; set; }

        [Column("is_free")]
        public bool IsFree { get; set; } = true;

        [Column("fee")]
        public decimal? Fee { get; set; }

        [Required]
        [Column("organizer_id")]
        public Guid OrganizerId { get; set; }

        [MaxLength(500)]
        [Column("featured_image")]
        public string FeaturedImage { get; set; }

        [MaxLength(20)]
        [Column("status")]
        public string Status { get; set; } = "Draft";

        [ForeignKey("OrganizerId")]
        public virtual Users Organizer { get; set; }
    }
}
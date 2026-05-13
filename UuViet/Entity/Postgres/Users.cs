using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using UuViet.Enums;

namespace UuViet.Entity.Postgres
{
    [Table("users")]
    public class Users : BaseEntity
    {
        [Column("user_id")]
        public Guid UserId { get; set; }

        [Required]
        [MaxLength(50)]
        [Column("username")]
        public string Username { get; set; }

        [Required]
        [MaxLength(100)]
        [EmailAddress]
        [Column("email")]
        public string Email { get; set; }

        [Required]
        [MaxLength(255)]
        [Column("password_hash")]
        public string PasswordHash { get; set; }

        [Required]
        [MaxLength(100)]
        [Column("full_name")]
        public string FullName { get; set; }

        [MaxLength(20)]
        [Column("phone")]
        public string Phone { get; set; }

        [Column("date_of_birth")]
        public DateTime? DateOfBirth { get; set; }

        [MaxLength(10)]
        [Column("gender")]
        public string Gender { get; set; }

        [Column("address")]
        public string Address { get; set; }

        [MaxLength(50)]
        [Column("city")]
        public string City { get; set; }

        [MaxLength(50)]
        [Column("country")]
        public string Country { get; set; } = "Vietnam";

        [Column("role")]
        public Guid? Role { get; set; }

        [MaxLength(255)]
        [Column("avatar_url")]
        public string AvatarUrl { get; set; }

        [Column("is_active")]
        public bool IsActive { get; set; } = true;

        [Column("email_verified")]
        public bool EmailVerified { get; set; }
        [Column("status")]
        public ActiveStatusEnum? Status { get; set; }
    }
}
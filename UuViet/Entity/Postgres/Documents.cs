using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UuViet.Entity.Postgres
{
    [Table("documents")]
    public class Documents : BaseEntity
    {
        [Column("document_id")]
        public Guid DocumentId { get; set; }

        [Required]
        [Column("application_id")]
        public Guid ApplicationId { get; set; }

        [Required]
        [MaxLength(100)]
        [Column("document_type")]
        public string DocumentType { get; set; }

        [Required]
        [MaxLength(200)]
        [Column("document_name")]
        public string DocumentName { get; set; }

        [Required]
        [MaxLength(500)]
        [Column("file_path")]
        public string FilePath { get; set; }

        [Column("file_size")]
        public int? FileSize { get; set; }

        [MaxLength(100)]
        [Column("mime_type")]
        public string MimeType { get; set; }

        [Column("upload_date")]
        public DateTime UploadDate { get; set; }

        [Column("is_verified")]
        public bool IsVerified { get; set; }

        [Column("verified_by")]
        public Guid? VerifiedBy { get; set; }

        [Column("verified_at")]
        public DateTime? VerifiedAt { get; set; }

        [ForeignKey("ApplicationId")]
        public virtual Applications Application { get; set; }

        [ForeignKey("VerifiedBy")]
        public virtual Users VerifiedByUser { get; set; }
    }
}
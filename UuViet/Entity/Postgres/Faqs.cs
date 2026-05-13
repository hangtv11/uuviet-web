using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UuViet.Entity.Postgres
{
    [Table("faqs")]
    public class Faqs : BaseEntity
    {
        [Column("faq_id")]
        public Guid FaqId { get; set; }

        [Required]
        [MaxLength(500)]
        [Column("question")]
        public string Question { get; set; }

        [Required]
        [Column("answer")]
        public string Answer { get; set; }

        [MaxLength(100)]
        [Column("category")]
        public string Category { get; set; }

        [Column("priority")]
        public int Priority { get; set; }

        [Column("is_active")]
        public bool IsActive { get; set; } = true;
    }
}
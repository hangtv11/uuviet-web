using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UuViet.Entity.Postgres
{
    [Table("tags")]
    public class Tags : BaseEntity
    {
        [Column("tag_id")]
        public Guid TagId { get; set; }

        [MaxLength(4)]
        [Column("id")]
        public string Id { get; set; }

        [MaxLength(255)]
        [Column("name")]
        public string Name { get; set; }

        [MaxLength(255)]
        [Column("slug")]
        public string slug { get; set; }

    }
}
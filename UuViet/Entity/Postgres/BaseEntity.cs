using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace UuViet.Entity.Postgres
{
    public abstract class BaseEntity
    {
        [Column("created_at")]
        public DateTime? CreatedAt { get; set; } = DateTime.Now.ToUniversalTime();
        [Column("updated_at")]
        public DateTime? UpdatedAt { get; set; } = DateTime.Now.ToUniversalTime();
    }
}
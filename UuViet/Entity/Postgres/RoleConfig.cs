using System.ComponentModel.DataAnnotations.Schema;

namespace UuViet.Entity.Postgres
{
    [Table("role_config")]
    public class RoleConfig : BaseEntity
    {
        [Column("role_id")]
        public Guid RoleId { get; set; }
        [Column("title")]
        public string Title { get; set; }
        [Column("created_by")]
        public string CreatedBy { get; set; }
    }
}

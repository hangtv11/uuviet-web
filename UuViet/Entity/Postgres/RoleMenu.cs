using System.ComponentModel.DataAnnotations.Schema;

namespace UuViet.Entity.Postgres
{
    [Table("role_menu")]
    public class RoleMenu : BaseEntity
    {
        [Column("menu_id")]
        public Guid MenuId { get; set; }
        [Column("role_id")]
        public Guid RoleId { get; set; }

        [NotMapped]
        public string MenuName { get; set; }
    }
}

using System.ComponentModel.DataAnnotations.Schema;

namespace UuViet.Entity.Postgres
{
    [Table("menu_config")]
    public class MenuConfig : BaseEntity
    {
        [Column("menu_id")]
        public Guid MenuId { get; set; }
        [Column("title")]
        public string Title { get; set; }
        [Column("code")]
        public string Code { get; set; }

    }
}

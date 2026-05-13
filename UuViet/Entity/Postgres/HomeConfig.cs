using System.ComponentModel.DataAnnotations.Schema;

namespace UuViet.Entity.Postgres
{
    [Table("home_page_config")]
    public class HomeConfig
    {
        [Column("id")]
        public Guid Id { get; set; }
        [Column("config_json")]
        public string ConfigJson { get; set; }
        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; }
    }
}

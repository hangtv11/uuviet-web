using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UuViet.Entity.Postgres
{
    [Table("categories")]
    public class Categories
    {
        [Column("category_title")]
        public string CategoryTitle { get; set; }
        [Column("id")]
        [Key]
        public string Id { get; set; }
        [Column("region")]
        public string Region { get; set; }
        [Column("type")]
        public string Type { get; set; }
        [Column("root")]
        public string Root { get; set; }
        [Column("slug")]
        public string Slug { get; set; }
        [Column("stt")]
        public int? STT { get; set; }
    }
}

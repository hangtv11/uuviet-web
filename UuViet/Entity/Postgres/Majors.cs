using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using UuViet.Enums;

namespace UuViet.Entity.Postgres
{
    [Table("majors")]
    public class Majors : BaseEntity
    {
        [Column("major_id")]
        public Guid MajorId { get; set; }

        [Required]
        [MaxLength(200)]
        [Column("major_name")]
        public string MajorName { get; set; }

        [MaxLength(200)]
        [Column("english_name")]
        public string EnglishName { get; set; }

        [MaxLength(100)]
        [Column("category")]
        public string Category { get; set; }

        [Column("description")]
        public string Description { get; set; }

        [Column("career_prospects")]
        public string CareerProspects { get; set; }

        [Column("duration_years")]
        public int? DurationYears { get; set; }

        [MaxLength(20)]
        [Column("degree_level")]
        public MajorDegreeLevelEnum? DegreeLevel { get; set; }

        [Column("is_popular")]
        public bool IsPopular { get; set; }
    }
}
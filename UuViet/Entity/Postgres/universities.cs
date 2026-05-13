using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UuViet.Entity.Postgres
{
    [Table("universities")]
    public class Schools : BaseEntity
    {
        [Column("university_id")]
        public Guid SchoolId { get; set; }
        
        [Required]
        [MaxLength(200)]
        [Column("university_name")]
        public string SchoolName { get; set; }
        
        [MaxLength(200)]
        [Column("english_name")]
        public string SchoolNameEn { get; set; }
        
        [Required]
        [MaxLength(50)]
        [Column("country")]
        public string Country { get; set; }
        
        [MaxLength(100)]
        [Column("city")]
        public string City { get; set; }
        
        [MaxLength(255)]
        [Column("website_url")]
        public string Website { get; set; }
        
        [MaxLength(255)]
        [Column("description")]
        public string Description { get; set; }

        [Column("tuition_fee_max")]
        public decimal? TuitionFeeMax { get; set; }

        [Column("tag_id")]
        public String TagId { get; set; }

        [Column("area")]
        public String Area { get; set; }

        [Column("logo_url")]
        public String Logo { get; set; }

        [Column("education_level")]
        public String EducationLevel { get; set; }

        [Column("tuition_fee_min")]
        public decimal? TuitionFeeMin { get; set; }

        [Column("ranking_national")]
        public int? RankingNational { get; set; }
        
        [Column("ranking_international")]
        public int? RankingInternational { get; set; }

        [Column("application_deadline")]
        public DateTime ApplicationDeadline { get; set; }

        [Column("is_active")]        
        public Boolean Status { get; set; } = false;
        [Column("address")]
        public string Address { get; set; }
        [Column("established_year")]
        public DateTime? EstablishedYear { get; set; }
        [Column("slug")]
        public string Slug { get; set; }

    }
}
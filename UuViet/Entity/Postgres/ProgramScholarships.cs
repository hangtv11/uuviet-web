using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using UuViet.Enums;

namespace UuViet.Entity.Postgres
{
    [Table("program_scholarships")]
    public class ProgramScholarships : BaseEntity
    {
        [Column("id")]
        public Guid Id { get; set; }  // uuid DEFAULT gen_random_uuid()


        [Column("category")]
        [MaxLength(50)]
        public string Category { get; set; }

        [Column("excerpt", TypeName = "text")]
        public string Excerpt { get; set; }

        [Column("title")]
        [MaxLength(200)]
        public string Title { get; set; }

        [Column("slug")]
        [MaxLength(50)]
        public string Slug { get; set; }

        [Column("type")]
        [MaxLength(20)]
        public ProgramScholarshipsTypeEnum? Type { get; set; }

        [Column("featured_image")]
        [MaxLength(200)]
        public string FeaturedImage { get; set; }

        [Column("region")]
        [MaxLength(50)]
        public string Region { get; set; }

        [Column("scholarship_type")]
        public ScholarshipTypeEnum? ScholarshipType { get; set; }

        [Column("amount_note", TypeName = "numeric")]
        public decimal? AmountNote { get; set; }

        [Column("support_amount")]
        [MaxLength(120)]
        public string SupportAmount { get; set; }

        [Column("deadline", TypeName = "date")]
        public DateTime? Deadline { get; set; }
        [Column("degree_level")]
        public MajorDegreeLevelEnum? DegreeLevel { get; set; }
        [Column("status")]
        public ContentStatusEnum? Status { get; set; }
        [Column("duration_time")]
        public string DurationTime { get; set; }
        [Column("address")]
        public string Address { get; set; }
        [NotMapped]
        public List<string> ListCategory
        {
            get
            {
                try
                {
                    return this.Category.Split(",").Select(x => x.Trim()).ToList();
                }
                catch
                {
                    return new List<string>();
                }
            }
        }
    }
}
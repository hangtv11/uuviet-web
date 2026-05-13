using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json;
using UuViet.Enums;

namespace UuViet.Entity.Postgres
{
    [Table("news")]
    public class News : BaseEntity
    {
        [Column("news_id")]
        public Guid NewsId { get; set; }

        [Required]
        [MaxLength(300)]
        [Column("title")]
        public string Title { get; set; }

        [Required]
        [MaxLength(300)]
        [Column("slug")]
        public string Slug { get; set; }

        [Required]
        [Column("content")]
        public string Content { get; set; }

        [Column("excerpt")]
        public string Excerpt { get; set; }

        [MaxLength(500)]
        [Column("featured_image")]
        public string FeaturedImage { get; set; }

        [Required]
        [Column("author_name")]
        public string AuthorName { get; set; }

        [MaxLength(100)]
        [Column("category")]
        public string Category { get; set; }

        [Column("tags")]
        public string Tags { get; set; }

        [MaxLength(20)]
        [Column("status")]
        public ContentStatusEnum? Status { get; set; }

        [Column("is_featured")]
        public bool IsFeatured { get; set; }

        [Column("view_count")]
        public int ViewCount { get; set; }

        [Column("published_at")]
        public DateTime? PublishedAt { get; set; }

        //[ForeignKey("AuthorId")]
        //public virtual Users Author { get; set; }
        [Column("address")]
        public string Address { get; set; }
        [Column("program")]
        public string Program { get; set; }
        [Column("support")]
        public string Support { get; set; }
        [Column("end_date")]
        public DateTime? EndDate { get; set; }
        [Column("priority")]
        public PriorityEnum? Priority { get; set; }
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
        [NotMapped]
        public List<string> ListTag
        {
            get
            {
                try
                {
                    return this.Tags.Split(",").Select(x => x.Trim()).ToList();
                }
                catch
                {
                    return new List<string>();
                }
            }
        }
    }
}
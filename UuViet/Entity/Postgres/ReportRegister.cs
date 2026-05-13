using System.ComponentModel.DataAnnotations.Schema;

using UuViet.Enums;

namespace UuViet.Entity.Postgres
{
    [Table("report_register")]
    public class ReportRegister
    {
        [Column("report_id")]
        public Guid ReportId { get; set; }
        [Column("category")]
        public string Category { get; set; }
        [Column("code")]
        public string Code { get; set; }
        [Column("user_name")]
        public string UserName { get; set; }
        [Column("campaign_id")]
        public Guid? CampaignId { get; set; }
        [Column("status")]
        public CustomerReportEnum? Status { get; set; }
        [Column("created_at")]
        public DateTime? CreatedAt { get; set; }
        [Column("updated_at")]
        public DateTime? UpdatedAt { get; set; }
        [Column("phone")]
        public string Phone { get; set; }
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

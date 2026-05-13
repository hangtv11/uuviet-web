using System;
using System.ComponentModel.DataAnnotations.Schema;
using UuViet.Enums;
using static Org.BouncyCastle.Crypto.Engines.SM2Engine;

namespace UuViet.Entity.Postgres
{
    [Table("campaign")]
    public class Campaign
    {
        //       campaign_id uuid NOT NULL DEFAULT gen_random_uuid(),
        //campaign_nam varchar(50) NULL,
        //code varchar(20) NULL,
        //code_hmac varchar(100) NULL,
        //user_id uuid NULL,
        //"status" int4 NULL DEFAULT 1,
        //created_at timestamp NULL DEFAULT CURRENT_TIMESTAMP,
        //updated_at timestamp NULL DEFAULT CURRENT_TIMESTAMP,

        [Column("campaign_id")]
        public Guid CampaignId { get; set; }
        [Column("code")]
        public string Code { get; set; }
        [Column("code_hmac")]
        public string CodeHmac { get; set; }
        [Column("campaign_name")]
        public string CampaignName { get; set; }
        [Column("user_id")]
        public Guid? UserId { get; set; }
        [Column("status")]
        public ContentStatusEnum? Status { get; set; }
        [Column("url")]
        public string Url { get; set; }
        [Column("created_at")]
        public DateTime? CreatedAt { get; set; }
        [Column("updated_at")]
        public DateTime? UpdatedAt { get; set; }
    }
}

using UuViet.Enums;

namespace UuViet.Dtos
{
    public class CampaignResDto
    {
        public Guid? CampaignId { get; set; }
        public string Code { get; set; }
        public string CampaignName { get; set; }
        public string Url { get; set; }
        public string CreatedAt { get; set; }
        public string UpdatedAt { get; set; }
        public string UserName { get; set; }
        public int Stt { get; set; } = 0;
        public ContentStatusEnum Status { get; set; }
        public string StatusShow { get; set; }
    }
}
namespace UuViet.Dtos
{
    public class CustomerReportResDto
    {
        public Guid? ReportId { get; set; }
        public string Code { get; set; }
        public string Created { get; set; }
        public int? Status { get; set; } = 3;
        public string UserName { get; set; }
        public string Campaign { get; set; }
        public string Category { get; set; }
        public string StatusName { get; set; }
        public Guid? CampaignId { get; set; }
        public int? Stt { get; set; }
    }
}

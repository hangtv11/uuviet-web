namespace UuViet.Dtos
{
    public class RequestDto
    {
        public string id { get; set; }
        public string parent_id { get; set; }
        public string name { get; set; }
        public int index { get; set; } = 1;
        public int page_size { get; set; } = 9;
        public Guid? program { get; set; }
        public string region { get; set; }
    }

    public class RequestAdminDto
    {
        public string id { get; set; }
        public string name { get; set; }
        public int index { get; set; } = 1;
        public int page_size { get; set; } = 15;
        public string category_id { get; set; }
        public int? priority { get; set; }
        public Guid? survey { get; set; }
        public string keyword { get; set; }
        public DateTime? fromDate { get; set; }
        public DateTime? toDate { get; set; }
        public int? status { get; set; }
    }
}

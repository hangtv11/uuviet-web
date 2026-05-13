namespace UuViet.Dtos
{
    public class ScholResDto
    {
        public int stt { get; set; }
        public Guid id { get; set; }
        public string name { get; set; }
        public string englishname { get; set; }
        public int? national { get; set; }
        public int? international { get; set; }
        public string address { get; set; }
        public string area { get; set; }
        public string description { get; set; }
    }

    public class ScholReqDto
    {
        public Guid? id { get; set; }
        public string name { get; set; }
        public string englishname { get; set; }
        public int? national { get; set; }
        public int? international { get; set; }
        public string websiteurl { get; set; }
        public string address { get; set; }
        public DateTime? year { get; set; }
        public string description { get; set; }
        public IFormFile CoverImage { get; set; } // File upload
        public string slug { get; set; }
    }
}

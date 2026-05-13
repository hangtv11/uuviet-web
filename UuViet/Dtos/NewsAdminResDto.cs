namespace UuViet.Dtos
{
    public class NewsAdminResDto
    {
        public Guid news_id { get; set; }
        public string title { get; set; }
        public string slug { get; set; }
        public string excerpt { get; set; }
        public string author_name { get; set; }
        public string category { get; set; }
        public string priority { get; set; }
        public int stt { get; set; }
        public int views { get; set; }
    }
}

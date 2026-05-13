using UuViet.Extension;

namespace UuViet.Dtos
{
    public class ResultDetailDto
    {
        public string content { get; set; }
        public string title { get; set; }
        public string path { get; set; }
        public string address { get; set; }
        public string program { get; set; }
        public string end_date { get; set; }
        public string support { get; set; }
        public Guid id { get; set; }
        public string created { get; set; }
        public string excerpt { get; set; }
        public string slug { get; set; }
        public string image { get; set; }
        public List<TocItem> toc { get; set; }
        public string from { get; set; }
        public List<TagDetail> tags { get; set; }
    }
    public class TagDetail
    {
        public string tag { get; set; }
        public string title { get; set; }
    }
}

namespace UuViet.Dtos
{
    public class CategoryResDto
    {
        public string Name { get; set; }
        public string Slug { get; set; }
        public string Root { get; set; }
        public string Id { get; set; }
        public Guid? CategoryId { get; set; }
        public int? Stt { get; set; }
    }
}

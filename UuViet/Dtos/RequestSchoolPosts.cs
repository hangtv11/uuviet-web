namespace UuViet.Dtos
{
    public class RequestSchoolPosts
    {
        public Guid? id { get; set; }
        public int index { get; set; } = 1;
        public int page_size { get; set; } = 9;
    }
}

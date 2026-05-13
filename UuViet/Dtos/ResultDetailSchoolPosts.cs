namespace UuViet.Dtos
{
    public class ResultDetailSchoolPosts : ResultDetailDto
    {
        public Guid schoolid { get; set; }
        public string area { get; set; }
        public string educationlevel { get; set; }
        public string deadline { get; set; }
    }
}

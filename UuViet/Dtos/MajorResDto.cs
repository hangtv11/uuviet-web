using Microsoft.AspNetCore.Identity;

namespace UuViet.Dtos
{
    public class ProgramScholarshipResDto
    {
        public int? Stt { get; set; }
        public string Title { get; set; }
        public string Excerpt { get; set; }
        public string DurationTime { get; set; }
        public string DeadLine { get; set; }
        public string Status { get; set; }
        public string Category { get; set; }
        public string nameEN { get; set; }
        public Guid id { get; set; }
        public string slug { get; set; }
        public string supportamount { get; set; }
        public string region { get; set; }
        public string degreelevel { get; set; }
    }

    public class ProgramScholarshipReqDto
    {
        public Guid? Id { get; set; }
        public string Title { get; set; }
        public string DurationTime { get; set; }
        public DateTime? Deadline { get; set; }
        public string Category { get; set; }
        public int? Status { get; set; } = 0;
        public string Excerpt { get; set; }
        public IFormFile CoverImage { get; set; } // File upload
        public string slug { get; set; }
        public string supportamount { get; set; }
        public string region { get; set; }
        public int? degreelevel { get; set; }
    }
}

namespace UuViet.Models
{
    public class BreadcrumbModel
    {
        public string Title { get; set; }
        public string Url { get; set; }
        public bool IsActive { get; set; }

        public BreadcrumbModel(string title, string url, bool isActive = false)
        {
            Title = title;
            Url = url;
            IsActive = isActive;
        }
    }
}
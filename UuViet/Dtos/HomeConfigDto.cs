namespace UuViet.Dtos
{
    public class HomeConfigDto
    {
        public HeroDto Hero { get; set; }
        public List<StatDto> Stats { get; set; }
        public List<PartnerDto> Partners { get; set; }
        public List<TimelineDto> Timeline { get; set; }
        public List<ServiceDto> Services { get; set; }
        public List<TestimonialDto> Testimonials { get; set; }
    }

    public class HeroDto
    {
        public string Badge { get; set; }
        public string Title { get; set; }
        public string Highlight { get; set; }
        public string Description { get; set; }
        public List<ButtonDto> Buttons { get; set; }
        public string Background { get; set; }
    }

    public class ButtonDto
    {
        public string Text { get; set; }
        public string Link { get; set; }
    }

    public class StatDto
    {
        public string Value { get; set; }
        public string Label { get; set; }
    }

    public class PartnerDto
    {
        public string Name { get; set; }
        public string Logo { get; set; }
    }

    public class TimelineDto
    {
        public string Time { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
    }

    public class ServiceDto
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string Icon { get; set; }
        public string Color { get; set; }
    }

    public class TestimonialDto
    {
        public string Content { get; set; }
        public string Name { get; set; }
        public string Meta { get; set; }
        public string Avatar { get; set; }
    }
}

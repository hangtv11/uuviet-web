using UuViet.Enums;

namespace UuViet.Dtos
{
    public class UserConfigResDto
    {
        public int stt { get; set; }
        public string username { get; set; }
        public string role { get; set; }
        public string status { get; set; }
        public string fullname { get; set; }
        public string createdby { get; set; }
        public Guid id { get; set; }
    }
    public class UserConfigReqDto
    {
        public string username { get; set; }
        public string fullname { get; set; }
        public Guid? userid { get; set; }
        public string password { get; set; }
        public Guid? role { get; set; }
        public ActiveStatusEnum status { get; set; } = ActiveStatusEnum.Inactive;
    }

    public class MenuConfigResDto
    {
        public int stt { get; set; }
        public string title { get; set; }
        public string menuname { get; set; }
        public string createdby { get; set; }
        public Guid id { get; set; }
    }

    public class RoleConfigReqDto
    {
        public Guid? roleid { get; set; }
        public string title { get; set; }
        public string category { get; set; }
    }
}

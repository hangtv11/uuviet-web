namespace UuViet.Models
{
    public class RedisSetting
    {
        public List<string> TcpServer { get; set; }
        public int Port { get; set; }
        public string Password { get; set; }
        public string ServiceName { get; set; }
    }
}

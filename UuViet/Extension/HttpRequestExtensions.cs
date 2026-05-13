namespace UuViet.Extension
{
    public static class HttpRequestExtensions
    {
        public static string GetBaseUrl(this HttpRequest request)
        {
            return $"{request.Scheme}://{request.Host}";
        }
        public static void SetBool(this ISession session, string key, bool value)
       => session.SetString(key, value.ToString());

        public static bool GetBool(this ISession session, string key)
            => bool.TryParse(session.GetString(key), out var v) && v;
    }

}

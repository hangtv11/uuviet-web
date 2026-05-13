namespace DuringTest.Common.Extension
{
    public static class DateTimeExtension
    {
        public static string GenarateId(int minute = 0)
        {
            var now = DateTime.Now.AddMinutes(minute);
            var idFirst = Convert.ToDecimal(now.ToString("yyyymmddHHmmss"));

            return $"{idFirst}";
        }

        public static string DateTimeNullToString(this DateTime? input)
        {
            if (!input.HasValue) return string.Empty;
            try
            {
                return input.Value.ToString("dd/MM/yyyy");
            }
            catch
            {
                return string.Empty;
            }
        }

        public static string DateTimeNullToFullTimeString(this DateTime? input)
        {
            if (!input.HasValue) return string.Empty;
            try
            {
                return input.Value.ToString("dd/MM/yyyy HH:mm");
            }
            catch
            {
                return string.Empty;
            }
        }
    }
}

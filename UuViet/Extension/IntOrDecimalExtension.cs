namespace DuringTest.Extension
{
    public static class IntOrDecimalExtension
    {
        public static string ConvertNumberToHour(this int? input)
        {
			try
			{
                if (input == null) return string.Empty;
                var hour = input / 60;
                var minu = input % 60;
                var hourStr = $"{hour}h";
                var minuStr = $"{minu}phút";
                return $"{(hour > 0 ? hourStr : "")}{(minu > 0 ? minuStr : "")}";

            }
			catch
			{
                return string.Empty;
			}
        }
    }
}

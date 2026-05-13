using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace DuringTest.Common.Extension
{
    public static class StringExtension
    {
        private const string _secretKey = "uu_viet_secret_key"; // Khóa bí mật dùng để tính HMAC

        public static bool IsNullOrEmpty(this string value)
        {
            return string.IsNullOrWhiteSpace(value);
        }

        public static DateTime? ConvertStringToDateTime(this string value)
        {
            if(value.IsNullOrEmpty())
                return null;
            try
            {
               return DateTime.ParseExact(value, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToUniversalTime();
            }
            catch 
            {
                return null;
            }
        }

        public static string ConvertDateToString(this DateTime? input){
            try
            {
                if (input == null) return string.Empty;
                return input.Value.ToString("yyyy-MM-dd");
            }
            catch
            {
                return string.Empty;
            }
        }

        public static string RenderColorChar(this int index){
            //#4E79A7 (Xanh dương đậm) #F28E2B (Cam tươi) #E15759 (Đỏ nhẹ) #76B7B2 (Xanh ngọc) #59A14F (Xanh lá)
            //#EDC948 (Vàng sáng) #B07AA1 (Tím pastel) #FF9DA7 (Hồng nhạt) #9C755F (Nâu nhạt) #BAB0AC (Xám trung tính)
            switch (index)
            {
                case 0: return "#4E79A7"; // Xanh dương đậm
                case 1: return "#F28E2B"; // Cam tươi
                case 2: return "#E15759"; // Đỏ nhẹ
                case 3: return "#76B7B2"; // Xanh ngọc
                case 4: return "#59A14F"; // Xanh lá
                case 5: return "#EDC948"; // Vàng sáng
                case 6: return "#B07AA1"; // Tím pastel
                case 7: return "#FF9DA7"; // Hồng nhạt
                case 8: return "#9C755F"; // Nâu nhạt
                case 9: return "#BAB0AC"; // Xám trung tính
                default:
                    // nếu index lớn hơn 9 thì quay vòng lại
                    return RenderColorChar(index % 10);
            }
        }

        // Tạo HMAC từ chuỗi với khóa bí mật
        public static string CreateHMAC(string data)
        {
            using (var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(_secretKey)))
            {
                byte[] hashBytes = hmac.ComputeHash(Encoding.UTF8.GetBytes(data));
                return Convert.ToBase64String(hashBytes); // trả về chuỗi base64 của HMAC
            }
        }
        // Xác minh HMAC
        public static bool VerifyHMAC(string data, string receivedHMAC)
        {
            string calculatedHMAC = CreateHMAC(data);
            return receivedHMAC == calculatedHMAC; // So sánh HMAC nhận được với HMAC tính lại
        }

        // cách verify:
        // VerifyHMAC(campaignCode, hmac);
    }
}

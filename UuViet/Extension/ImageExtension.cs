using Org.BouncyCastle.Asn1.Ocsp;

namespace UuViet.Extension
{
    public static class ImageExtension
    {
        public static async Task<string> SaveImage(IFormFile image)
        {
            string imageFileName = string.Empty;

            if (image != null && image.Length > 0)
            {
                // Tạo thư mục theo năm/tháng/ngày
                string datePath = Path.Combine(
                    DateTime.Now.Year.ToString(),
                    DateTime.Now.Month.ToString("D2"),
                    DateTime.Now.Day.ToString("D2")
                );

                string uploadFolder = Path.Combine("wwwroot", "uploads", datePath);

                // Nếu thư mục chưa có thì tạo mới
                if (!Directory.Exists(uploadFolder))
                {
                    Directory.CreateDirectory(uploadFolder);
                }

                // Tạo tên file duy nhất
                var fileName = $"{Guid.NewGuid()}_{Path.GetFileName(image.FileName)}";
                var savePath = Path.Combine(uploadFolder, fileName);

                // Lưu file
                using (var stream = new FileStream(savePath, FileMode.Create))
                {
                    await image.CopyToAsync(stream);
                }

                // Trả về đường dẫn tương đối để lưu DB
                imageFileName = $"/uploads/{datePath.Replace("\\", "/")}/{fileName}";
            }

            return imageFileName;
        }

    }
}

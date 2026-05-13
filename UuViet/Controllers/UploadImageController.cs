using Microsoft.AspNetCore.Mvc;

namespace UuViet.Controllers
{
    public class UploadImageController : Controller
    {
        [HttpPost]
        public async Task<IActionResult> UploadImage(IFormFile upload)
        {
            if (upload == null || upload.Length == 0)
                return BadRequest();

            var fileName = Guid.NewGuid() + Path.GetExtension(upload.FileName);
            var filePath = Path.Combine("wwwroot/uploads", fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await upload.CopyToAsync(stream);
            }

            var url = $"{Request.Scheme}://{Request.Host}/uploads/{fileName}";

            // trả về đúng format CKEditor simpleUpload mong đợi
            return Ok(new { url });
        }
    }
}

using System.Security.Claims;

using DuringTest;
using DuringTest.Common.Extension;

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using Newtonsoft.Json;

using UuViet.Dtos;
using UuViet.Entity.Postgres;
using UuViet.Enums;
using UuViet.Extension;
using UuViet.Models;

namespace UuViet.Areas.Admin.Controllers
{
    [Area("admin")]
    public class NewsController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IRedisService _redis;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public NewsController(AppDbContext context, IRedisService redis, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _redis = redis;
            _httpContextAccessor = httpContextAccessor;
        }

        public IActionResult Index()
        {
            var user = _httpContextAccessor.HttpContext?.Session.GetString("UserSession");
            if (user == null)//chưa login -> seccsion là null
            {
                return Redirect("/admin/login");
            }
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> GetData([FromBody] RequestAdminDto request)
        {
            try
            {
                var data_raw = await GetDataRedisExtension.NewsRedisData(_context, _redis);
                var categories = await GetDataRedisExtension.CategoryRedisData(_context, _redis);

                if (request == null) request = new RequestAdminDto();

                request.index = request.index == 0 ? 1 : request.index;

                var dic_category = categories.ToDictionary(x => x.Id, z => z.CategoryTitle);
                var all_data = data_raw.OrderByDescending(x => x.Priority.HasValue)
                                       .ThenByDescending(x => x.Priority).ToList();

                if (!request.category_id.IsNullOrEmpty())
                    all_data = all_data.Where(x => x.ListCategory.Any(z => z == request.category_id)).ToList();
                if (!request.name.IsNullOrEmpty())
                {
                    request.name = request.name.ToLower();
                    all_data = all_data.Where(x => x.Title.ToLower().Contains(request.name)).ToList();
                }
                if (!request.keyword.IsNullOrEmpty())
                {
                    request.keyword = request.keyword.ToLower();
                    all_data = all_data.Where(x => x.Title.ToLower().Contains(request.keyword)).ToList();
                }
                if (request.status.HasValue)
                    all_data = all_data.Where(x => (int)x.Priority == request.priority).ToList();

                var data = all_data.Skip((request.index - 1) * request.page_size).Take(request.page_size)
                                   .Select((item, idx) => new NewsAdminResDto()
                                   {
                                       stt = (request.index - 1) * request.page_size + idx + 1,
                                       news_id = item.NewsId,
                                       author_name = item.AuthorName,
                                       excerpt = item.Excerpt,
                                       slug = item.Slug,
                                       title = item.Title,
                                       category = string.Format(", ", item.ListCategory.Select(x => dic_category.GetValueOrDefault(x, string.Empty)).ToList()),
                                       priority = item.Priority.GetPriorityDescription()
                                   }).ToList();

                return Json(new
                {
                    request.index,
                    request.page_size,
                    total = all_data.Count,
                    thong_tin = data,
                    start = (request.index - 1) * request.page_size,
                    end = request.page_size * request.index
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "lấy lại dữ liệu",
                    error = ex.Message
                });
            }

        }
        [HttpPost]
        public async Task<IActionResult> UploadImage(IFormCollection form)
        {
            var file = form.Files.FirstOrDefault();
            if (file == null || file.Length == 0)
                return BadRequest(new { error = "Không có file hoặc file rỗng." });

            // Đảm bảo thư mục uploads tồn tại
            var uploadDir = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
            if (!Directory.Exists(uploadDir))
            {
                Directory.CreateDirectory(uploadDir);
            }

            // Tạo tên file duy nhất
            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            var filePath = Path.Combine(uploadDir, fileName);

            // Lưu file
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            // Trả về URL public
            var url = $"{Request.Scheme}://{Request.Host}/uploads/{fileName}";

            return Ok(new { url = url });
        }

        [HttpGet]
        public async Task<IActionResult> Details([FromQuery] Guid id)
        {
            try
            {
                var data = await _context.News.FindAsync(id);

                if (data == null)
                    return Json(new
                    {
                        success = false,
                        message = "lấy lại dữ liệu",
                    });
                return Json(data);
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "lấy lại dữ liệu",
                    error = ex.Message
                });
            }
        }

        [HttpGet]
        public async Task<IActionResult> Delete([FromQuery] Guid id)
        {
            try
            {
                var data = await _context.News.FindAsync(id);

                if (data == null)
                    return Json(new
                    {
                        success = false,
                        message = BusinessConstant.NotFoundMessage,
                        error = BusinessConstant.NotFound
                    });
                data.Status = ContentStatusEnum.Delete;

                _context.News.Update(data);
                await _context.SaveChangesAsync();
                await _redis.ClearCache($"{BusinessConstant.Redis_Root}_{BusinessConstant.News_Redis}");

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "lấy lại dữ liệu",
                    error = ex.Message
                });
            }
        }

        [HttpGet]
        public async Task<IActionResult> Categories()
        {
            var categories = await GetDataRedisExtension.CategoryRedisData(_context, _redis);

            var data = categories.Select(x => new { id = x.Id, name = x.CategoryTitle }).ToList();
            return Json(data);
        }
        [HttpGet]
        public async Task<IActionResult> Tags()
        {
            var tags = await GetDataRedisExtension.TagsRedisData(_context, _redis);

            var data = tags.Select(x => new { id = x.Id, name = x.Name }).ToList();
            return Json(data);
        }

        [HttpGet]
        public async Task<IActionResult> ScholarshipTreeInfo([FromQuery] string root)
        {
            var categories = await GetDataRedisExtension.CategoryRedisData(_context, _redis);

            var data = ExtensionQueryDataBase.GetScholarshipTree(categories, root);

            return Json(data.Where(x => x.Root != "0").Select(x => new { id = x.Id, name = x.CategoryTitle }));
        }

        [HttpPost]
        public async Task<IActionResult> Save([FromForm] NewsDto request)
        {
            try
            {
                string imageFileName = string.Empty;
                if (request.CoverImage != null && request.CoverImage.Length > 0)
                {
                    imageFileName = await ImageExtension.SaveImage(request.CoverImage);
                }
                if (request.NewsId.HasValue)
                {
                    var find_old = await _context.News.FindAsync(request.NewsId);
                    if (find_old == null) return Json(new
                    {
                        success = false,
                        message = "Không tìm thấy dữ liệu",
                        error = BusinessConstant.NotFound
                    });

                    find_old.Title = request.Title;
                    find_old.FeaturedImage = imageFileName.IsNullOrEmpty() ? find_old.FeaturedImage : imageFileName;
                    find_old.Category = request.Category;
                    find_old.Tags = request.Tags;
                    find_old.Slug = request.Slug;
                    find_old.Priority = (PriorityEnum)request.Priority;
                    find_old.Status = (ContentStatusEnum)request.Status;
                    find_old.UpdatedAt = DateTime.Now.ToUniversalTime();
                    find_old.AuthorName = User.Identity.Name;
                    _context.News.Update(find_old);
                }
                else
                {

                    await _context.News.AddAsync(new News()
                    {
                        NewsId = Guid.NewGuid(),
                        Category = request.Category,
                        Tags = request.Tags,
                        Slug = request.Slug,
                        Title = request.Title,
                        Content = request.Content,
                        Excerpt = request.Excerpt,
                        Priority = (PriorityEnum)request.Priority,
                        Status = (ContentStatusEnum)request.Status,
                        FeaturedImage = imageFileName,
                        AuthorName = User.Identity.Name ?? string.Empty
                    });
                }
                await _context.SaveChangesAsync();
                // Xóa cache
                await _redis.ClearCache($"{BusinessConstant.Redis_Root}_{BusinessConstant.News_Redis}");
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "lấy lại dữ liệu",
                    error = ex.Message
                });
            }

        }

    }

    public class NewsDto
    {
        public Guid? NewsId { get; set; }
        public string Title { get; set; }
        public int? Status { get; set; } = 0;
        public string Category { get; set; }   // Có thể là string JSON nếu nhiều category
        public string Tags { get; set; }       // Tương tự
        public string Content { get; set; }
        public string Excerpt { get; set; }
        public int? Priority { get; set; } = 1;
        public string Slug { get; set; }

        public IFormFile CoverImage { get; set; } // File upload
    }
}

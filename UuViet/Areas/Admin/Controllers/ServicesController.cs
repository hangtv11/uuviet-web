using DuringTest;
using DuringTest.Common.Extension;

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using UuViet.Dtos;
using UuViet.Entity.Postgres;
using UuViet.Enums;
using UuViet.Extension;
using UuViet.Models;

namespace UuViet.Areas.Admin.Controllers
{
    [Area("admin")]
    public class ServicesController : Controller
    {
        private readonly IRedisService _redis;
        private readonly AppDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        public ServicesController(IRedisService redis, AppDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _redis = redis;
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        public ActionResult Index()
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
                var data_raw = await GetDataRedisExtension.ProgramScholarshipRedisData(_context, _redis);
                var data_category = await GetDataRedisExtension.CategoryRedisData(_context, _redis);


                if (request == null) request = new RequestAdminDto();
                if (!request.keyword.IsNullOrEmpty())
                {
                    request.keyword = request.keyword.ToLower();
                    data_raw = data_raw.Where(x => x.Title.ToLower().Contains(request.keyword)).ToList();
                }
                var dic_category = data_category.ToDictionary(x => x.Id, z => z.CategoryTitle);

                request.index = request.index == 0 ? 1 : request.index;

                var data = data_raw.Where(x => x.Type == ProgramScholarshipsTypeEnum.Service).Skip((request.index - 1) * request.page_size).Take(request.page_size)
                                   .Select((item, idx) => new ProgramScholarshipResDto()
                                   {
                                       Stt = (request.index - 1) * request.page_size + idx + 1,
                                       Category = string.Format(", ", item.ListCategory.Select(x => dic_category.GetValueOrDefault(x, string.Empty)).ToList()),
                                       Status = item.Status.GetContentStatusDescription(),
                                       Excerpt = item.Excerpt ?? "",
                                       Title = item.Title ?? "",
                                       
                                   }).ToList();

                return Json(new
                {
                    request.index,
                    request.page_size,
                    total = data_raw.Where(x => x.Type == ProgramScholarshipsTypeEnum.Service).Count(),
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

        [HttpGet]
        public async Task<IActionResult> Details([FromQuery] Guid id)
        {
            var data = await _context.ProgramScholarships.FindAsync(id);
            if (data == null)
                return Json(new
                {
                    success = false,
                    message = "lấy lại dữ liệu",
                });
            return Json(data);
        }

        [HttpPost]
        public async Task<IActionResult> Save([FromForm] ProgramScholarshipReqDto request)
        {
            try
            {
                string imageFileName = string.Empty;
                if (request.CoverImage != null && request.CoverImage.Length > 0)
                {
                    imageFileName = await ImageExtension.SaveImage(request.CoverImage);
                }

                #region check slug đã có trong bảng category chưa để update
                int id_category = 0;
                var check_exist = await _context.Categories.Where(x => x.Slug == request.slug).FirstOrDefaultAsync();
                if (check_exist != null)
                {
                    check_exist.CategoryTitle = request.Title;
                    id_category = int.Parse(check_exist.Id);
                    _context.Categories.Update(check_exist);
                }
                else
                {
                    id_category = await _context.Categories.Where(x => x.Id != null).Select(x => int.Parse(x.Id)).MaxAsync();
                    id_category++;
                    await _context.Categories.AddAsync(new Categories()
                    {
                        CategoryTitle = request.Title,
                        Id = $"{id_category}",
                        Slug = request.slug,
                        Root = "0"
                    });
                }
                await _redis.ClearCache($"{BusinessConstant.Redis_Root}_{BusinessConstant.Categories_Redis}");
                #endregion

                if (request.Id.HasValue)
                {
                    var find_old = await _context.ProgramScholarships.FindAsync(request.Id);
                    if (find_old == null) return Json(new
                    {
                        success = false,
                        message = "Không tìm thấy dữ liệu",
                        error = BusinessConstant.NotFound
                    });

                    find_old.Title = request.Title;
                    find_old.FeaturedImage = imageFileName.IsNullOrEmpty() ? find_old.FeaturedImage : imageFileName;
                    find_old.Category = $"{id_category}";
                    find_old.Status = (ContentStatusEnum)request.Status;
                    find_old.UpdatedAt = DateTime.Now.ToUniversalTime();
                    _context.ProgramScholarships.Update(find_old);
                }
                else
                {

                    await _context.ProgramScholarships.AddAsync(new ProgramScholarships()
                    {
                        Id = Guid.NewGuid(),
                        Category = $"{id_category}",
                        Title = request.Title,
                        Excerpt = request.Excerpt,
                        Status = (ContentStatusEnum)request.Status,
                        FeaturedImage = imageFileName,
                    });
                }

               

                await _context.SaveChangesAsync();
                // Xóa cache
                await _redis.ClearCache($"{BusinessConstant.Redis_Root}_{BusinessConstant.ProgramScholarship_Redis}");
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
}

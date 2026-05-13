using DuringTest;
using DuringTest.Common.Extension;

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using UuViet.Dtos;
using UuViet.Entity.Postgres;
using UuViet.Extension;
using UuViet.Models;

namespace UuViet.Areas.Admin.Controllers
{
    [Area("admin")]
    public class SchoolController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IRedisService _redis;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public SchoolController(AppDbContext context, IRedisService redis, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _redis = redis;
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
                var data_raw = await GetDataRedisExtension.UniversityRedisData(_context, _redis);

                if (request == null) request = new RequestAdminDto();
                if (!request.keyword.IsNullOrEmpty())
                {
                    request.keyword = request.keyword.ToLower();
                    data_raw = data_raw.Where(x => x.SchoolName.ToLower().Contains(request.keyword)).ToList();
                }

                request.index = request.index == 0 ? 1 : request.index;

                var data = data_raw.Skip((request.index - 1) * request.page_size).Take(request.page_size)
                                   .Select((item, idx) => new ScholResDto()
                                   {
                                       stt = (request.index - 1) * request.page_size + idx + 1,
                                       id = item.SchoolId,
                                       name = item.SchoolName,
                                       englishname = item.SchoolNameEn,
                                       national = item.RankingNational,
                                       international = item.RankingInternational,
                                       address = item.Address,
                                       area = item.Area,
                                       description = item.Description,
                                   }).ToList();

                return Json(new
                {
                    request.index,
                    request.page_size,
                    total = data_raw.Count,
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
            var data = await _context.Schools.FindAsync(id);
            if (data == null)
                return Json(new
                {
                    success = false,
                    message = "lấy lại dữ liệu",
                });
            return Json(data);
        }

        [HttpPost]
        public async Task<IActionResult> Save([FromForm] ScholReqDto request)
        {
            try
            {
                string imageFileName = string.Empty;
                if (request.CoverImage != null && request.CoverImage.Length > 0)
                {
                    imageFileName = await ImageExtension.SaveImage(request.CoverImage);
                }

                if (request.id.HasValue)
                {
                    var find_old = await _context.Schools.FindAsync(request.id);
                    if (find_old == null) return Json(new
                    {
                        success = false,
                        message = "Không tìm thấy dữ liệu",
                        error = BusinessConstant.NotFound
                    });

                    find_old.SchoolName = request.name;
                    find_old.SchoolNameEn = request.englishname;
                    find_old.Address = request.address;
                    find_old.RankingInternational = request.international;
                    find_old.RankingNational = request.national;
                    find_old.Website = request.websiteurl;
                    find_old.Description = request.description;
                    find_old.UpdatedAt = DateTime.Now.ToUniversalTime();
                    _context.Schools.Update(find_old);
                }
                else
                {

                    await _context.Schools.AddAsync(new Schools()
                    {
                        SchoolId = Guid.NewGuid(),
                        SchoolName = request.name,
                        SchoolNameEn = request.englishname,
                        Address = request.address,
                        RankingInternational = request.international,
                        RankingNational = request.national,
                        Website = request.websiteurl,
                        Description = request.description,
                    });
                }

                #region check slug đã có trong bảng category chưa để update

                var check_exist = await _context.Categories.Where(x => x.Slug == request.slug).FirstOrDefaultAsync();
                if (check_exist != null)
                {
                    check_exist.CategoryTitle = request.name;

                    _context.Categories.Update(check_exist);
                }
                else
                {
                    var maxId = await _context.Categories.Where(x => x.Id != null).Select(x => int.Parse(x.Id)).MaxAsync();

                    await _context.Categories.AddAsync(new Categories()
                    {
                        CategoryTitle = request.name,
                        Id = $"{maxId + 1}",
                        Slug = request.slug,
                    });
                }
                await _redis.ClearCache($"{BusinessConstant.Redis_Root}_{BusinessConstant.Categories_Redis}");
                #endregion

                await _context.SaveChangesAsync();
                // Xóa cache
                await _redis.ClearCache($"{BusinessConstant.Redis_Root}_{BusinessConstant.Universities}");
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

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
    public class ScholarshipController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IRedisService _redis;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ScholarshipController(AppDbContext context, IRedisService redis, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _redis = redis;
            _httpContextAccessor = httpContextAccessor;
        }

        public ActionResult Index()
        {
            var user = _httpContextAccessor.HttpContext?.Session.GetString("UserSession");
            //if (user == null)//chưa login -> seccsion là null
            //{
            //    return Redirect("/admin/login");
            //}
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
                var data = data_raw.Where(x => x.Type == ProgramScholarshipsTypeEnum.Scholarship).Skip((request.index - 1) * request.page_size).Take(request.page_size)
                                      .Select((item, idx) => new ProgramScholarshipResDto()
                                      {
                                          Stt = (request.index - 1) * request.page_size + idx + 1,
                                          Category = string.Format(", ", item.ListCategory.Select(x => dic_category.GetValueOrDefault(x, string.Empty)).ToList()),
                                          Status = item.Status.GetContentStatusDescription(),
                                          Excerpt = item.Excerpt ?? "",
                                          Title = item.Title ?? "",
                                          DeadLine = item.Deadline.DateTimeNullToFullTimeString(),
                                          id = item.Id,
                                          supportamount = item.SupportAmount ?? "",
                                          degreelevel = item.DegreeLevel.GetMajorDescription(),
                                          region= dic_category.GetValueOrDefault(item.Region ?? "0", string.Empty),
                                          slug = item.Slug,
                                      }).ToList();

                return Json(new
                {
                    request.index,
                    request.page_size,
                    total = data_raw.Where(x => x.Type == ProgramScholarshipsTypeEnum.Major).Count(),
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
                        Root = "96"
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
                    find_old.Status = (ContentStatusEnum)request.Status;
                    find_old.UpdatedAt = DateTime.Now.ToUniversalTime();
                    find_old.Deadline = request.Deadline;
                    find_old.Region = request.region.Replace("\"", "");
                    find_old.DegreeLevel = (MajorDegreeLevelEnum)request.degreelevel;
                    find_old.Slug = request.slug;
                    find_old.Category = $"{id_category}";
                    find_old.SupportAmount = request.supportamount;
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
                        DurationTime = request.DurationTime,
                        Deadline = request.Deadline,
                        Region = request.region.Replace("\"", ""),
                        DegreeLevel = (MajorDegreeLevelEnum)request.degreelevel,
                        Slug = request.slug,
                        SupportAmount = request.supportamount,
                        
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

        [HttpGet]
        public async Task<IActionResult> Delete([FromQuery] Guid id)
        {
            try
            {
                var data = await _context.ProgramScholarships.FindAsync(id);
                if (data == null)
                    return Json(new
                    {
                        success = false,
                        message = BusinessConstant.NotFoundMessage,
                        error = BusinessConstant.NotFound
                    });
                _context.ProgramScholarships.Remove(data);
                await _context.SaveChangesAsync();

                await _redis.ClearCache($"{BusinessConstant.ProgramScholarship_Redis}_{BusinessConstant.ProgramScholarship_Redis}");

                return Json(data);
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = ex.Message,
                    error = BusinessConstant.NotFound
                });
            }
        }
    }
}                                                                                               

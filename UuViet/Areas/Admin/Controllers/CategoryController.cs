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
    public class CategoryController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IRedisService _redis;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CategoryController(AppDbContext context, IRedisService redis, IHttpContextAccessor httpContextAccessor)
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
                var data_raw = await GetDataRedisExtension.CategoryRedisData(_context, _redis);

                if (request == null) request = new RequestAdminDto();

                if(!request.keyword.IsNullOrEmpty()){
                    request.keyword = request.keyword.ToLower();
                    data_raw = data_raw.Where(x => x.CategoryTitle.ToLower().Contains(request.keyword)).ToList();
                }
                request.index = request.index == 0 ? 1 : request.index;
                var dic_category = data_raw.ToDictionary(x => x.Id, z => z.CategoryTitle);
                var data = data_raw.Skip((request.index - 1) * request.page_size).Take(request.page_size)
                                   .Select((item, idx) => new CategoryResDto()
                                   {
                                       Id = item.Id,
                                       Root = dic_category.GetValueOrDefault(item.Root ?? "0", ""),
                                       Name = item.CategoryTitle,
                                       Slug = item.Slug,
                                       Stt = (request.index - 1) * request.page_size + idx + 1,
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

        [HttpPost]
        public async Task<IActionResult> Save([FromBody] CategoryResDto request)
        {
            try
            {
                if (!request.Id.IsNullOrEmpty())
                {
                    var old_value = await _context.Categories.FindAsync(request.Id);
                    if (old_value == null) return Json(new
                    {
                        success = false,
                        message = "Không tìm thấy dữ liệu",
                        error = BusinessConstant.NotFound
                    });
                    old_value.CategoryTitle = request.Name;
                    old_value.Slug = request.Slug;
                    old_value.Root = request.Root;

                    _context.Categories.Update(old_value);
                }
                else
                {
                    var check_exist = await _context.Categories.Where(x => x.Slug == request.Slug).FirstOrDefaultAsync();
                    if (check_exist != null) return Json(new
                    {
                        success = false,
                        message = $"Đã tồn tại banr ghi với slug {request.Slug}",
                        error = BusinessConstant.NotFound
                    });

                    var id_new = await _context.Categories.Where(c => c.Id.All(char.IsDigit)).MaxAsync(c => Convert.ToInt32(c.Id));

                    await _context.Categories.AddAsync(new Categories()
                    {
                        Id = $"{id_new + 1}",
                        CategoryTitle = request.Name,
                        Root = request.Root,
                        Slug = request.Slug,
                    });

                    await _context.SaveChangesAsync();
                }

                await _redis.ClearCache($"{BusinessConstant.Redis_Root}_{BusinessConstant.Campaign_Redis}");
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
        public async Task<IActionResult> Delete([FromQuery] string id)
        {
            try
            {
                var data = await _context.Categories.FindAsync(id);
                if (data == null)
                    return Json(new
                    {
                        success = false,
                        message = BusinessConstant.NotFoundMessage,
                        error = BusinessConstant.NotFound
                    });
                _context.Categories.Remove(data);
                await _context.SaveChangesAsync();

                await _redis.ClearCache($"{BusinessConstant.Categories_Redis}_{BusinessConstant.Categories_Redis}");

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

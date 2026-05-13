using System.Data;

using DuringTest;
using DuringTest.Common.Extension;

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using Newtonsoft.Json;

using StackExchange.Redis;

using UuViet.Dtos;
using UuViet.Entity.Postgres;
using UuViet.Enums;
using UuViet.Extension;
using UuViet.Models;

namespace UuViet.Areas.Admin.Controllers
{
    [Area("admin")]
    public class CustomerController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IRedisService _redis;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CustomerController(AppDbContext context, IRedisService redis, IHttpContextAccessor httpContextAccessor)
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

        [HttpGet]
        public async Task<IActionResult> Details([FromQuery] Guid id)
        {
            try
            {
                var data = await _context.ReportRegisters.FindAsync(id);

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
        [HttpPost]
        public async Task<IActionResult> GetData([FromBody] RequestAdminDto request)
        {
            try
            {
                var categories = await GetDataRedisExtension.CategoryRedisData(_context, _redis);
                var campaigns = await GetDataRedisExtension.CampaignRedisData(_context, _redis);

                var all_data = (await GetDataRedisExtension.ReportRegisterRedisData(_context, _redis)).OrderBy(x => x.CreatedAt).ToList();

                if (request == null) request = new RequestAdminDto();

                request.index = request.index == 0 ? 1 : request.index;

                var dic_category = categories.ToDictionary(x => x.Id, z => z.CategoryTitle);
                var dic_campaign = campaigns.ToDictionary(x => x.CampaignId, z => z.CampaignName);

                // Lấy thông tin của thông tin khách hàng đăng ký
                //var all_data = await _context.ReportRegisters.OrderBy(x => x.CreatedAt).ToListAsync();
                if (!request.category_id.IsNullOrEmpty())
                    all_data = all_data.Where(x => x.ListCategory.Any(z => z == request.category_id)).ToList();
                if (request.survey.HasValue)
                    all_data = all_data.Where(x => x.CampaignId == request.survey).ToList();

                if (!request.keyword.IsNullOrEmpty())
                {
                    request.keyword = request.keyword.ToLower();
                    all_data = all_data.Where(x => x.UserName.ToLower().Contains(request.keyword)).ToList();
                }

                var data = all_data.Skip((request.index - 1) * request.page_size).Take(request.page_size)
                                   .Select((item, idx) => new CustomerReportResDto()
                                   {

                                       Stt = (request.index - 1) * request.page_size + idx + 1,
                                       ReportId = item.ReportId,
                                       Code = item.Code,
                                       StatusName = item.Status.GetCustomerDescription(),
                                       Campaign = dic_campaign.GetValueOrDefault(item.CampaignId ?? Guid.NewGuid(), string.Empty),
                                       Category = dic_category.GetValueOrDefault(item.Category, string.Empty),
                                       UserName = item.UserName,
                                       Created = item.CreatedAt.DateTimeNullToFullTimeString()
                                       //slug = item.Slug,
                                       //title = item.Title,
                                       //category = string.Format(", ", item.ListCategory.Select(x => dic_category.GetValueOrDefault(x, string.Empty)).ToList()),
                                       //priority = item.Priority.ConvertPriorityToTag()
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
        public async Task<IActionResult> Save([FromBody] CustomerReportResDto request)
        {
            try
            {
                var old_value = await _context.ReportRegisters.FindAsync(request.ReportId);
                if (old_value == null) return Json(new
                {
                    success = false,
                    message = "Không tìm thấy dữ liệu",
                    error = BusinessConstant.NotFound
                });
                old_value.Status = (CustomerReportEnum)request.Status;
                old_value.Category = request.Category;
                old_value.CampaignId = request.CampaignId;

                _context.ReportRegisters.Update(old_value);


                await _context.SaveChangesAsync();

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
    }
}

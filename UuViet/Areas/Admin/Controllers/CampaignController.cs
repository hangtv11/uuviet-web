using DuringTest;
using DuringTest.Common.Extension;

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using Newtonsoft.Json;
using StackExchange.Redis;

using System.Security.Claims;

using UuViet.Dtos;
using UuViet.Entity.Postgres;
using UuViet.Extension;
using UuViet.Models;

namespace UuViet.Areas.Admin.Controllers
{
    [Area("admin")]
    public class CampaignController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IRedisService _redis;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CampaignController(AppDbContext context, IRedisService redis, IHttpContextAccessor httpContextAccessor)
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
                var data_raw = await GetDataRedisExtension.CampaignRedisData(_context, _redis);
                var users = await GetDataRedisExtension.UsersRedisData(_context, _redis);

                if (request == null) request = new RequestAdminDto();

                var user_dic = users.ToDictionary(x => x.UserId, z => z.Username);

                request.index = request.index == 0 ? 1 : request.index;

                if (!request.keyword.IsNullOrEmpty())
                {
                    request.keyword = request.keyword.ToLower();
                    data_raw = data_raw.Where(x => x.CampaignName.ToLower().Contains(request.keyword)).ToList();
                }
                var data = data_raw.Skip((request.index - 1) * request.page_size).Take(request.page_size)
                                   .Select((item, idx) => new CampaignResDto()
                                   {
                                       CampaignId = item.CampaignId,
                                       Stt = (request.index - 1) * request.page_size + idx + 1,
                                       CampaignName = item.CampaignName,
                                       Code = item.Code,
                                       CreatedAt = item.CreatedAt.DateTimeNullToFullTimeString(),
                                       UpdatedAt = item.UpdatedAt.DateTimeNullToFullTimeString(),
                                       Url = $"{HttpContext.Request.GetBaseUrl()}/contact/{item.Url}",
                                       UserName = user_dic.GetValueOrDefault(item.UserId ?? Guid.NewGuid(), string.Empty),
                                       StatusShow = item.Status.GetContentStatusDescription()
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
        public async Task<IActionResult> Save([FromBody] CampaignResDto request)
        {
            try
            {
                if (request.CampaignId.HasValue)
                {
                    var old_value = await _context.Campaigns.FindAsync(request.CampaignId);
                    if (old_value == null) return Json(new
                    {
                        success = false,
                        message = "Không tìm thấy dữ liệu",
                        error = BusinessConstant.NotFound
                    });
                    old_value.Status = request.Status;
                    old_value.CampaignName = request.CampaignName;
                    old_value.UpdatedAt = DateTime.Now.ToUniversalTime();

                    _context.Campaigns.Update(old_value);
                    await _context.SaveChangesAsync();
                }
                else
                {
                    var check_exist = await _context.Campaigns.Where(x => x.Code == request.Code).FirstOrDefaultAsync();
                    if (check_exist != null) return Json(new
                    {
                        success = false,
                        message = "Đã tồn tại mã chiến dịch",
                        error = BusinessConstant.NotFound
                    });

                    var new_id = Guid.NewGuid();
                    var code_hmac = StringExtension.CreateHMAC(request.Code);
                    await _context.Campaigns.AddAsync(new Campaign()
                    {
                        CampaignId = new_id,
                        CampaignName = request.CampaignName,
                        Code = request.Code,
                        CodeHmac = code_hmac,
                        Status = request.Status,
                        CreatedAt = DateTime.Now.ToUniversalTime(),
                        UpdatedAt = DateTime.Now.ToUniversalTime(),
                        UserId = Guid.TryParse(User.FindFirstValue(ClaimTypes.Sid), out var g) ? g : null,
                        Url = $"?code={code_hmac}"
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
        public async Task<IActionResult> Details([FromQuery] Guid id)
        {
            var data = await _context.Campaigns.FindAsync(id);
            if (data == null)
                return Json(new
                {
                    success = false,
                    message = "lấy lại dữ liệu",
                });
            return Json(data);
        }

        public IActionResult Report() => View();
        [HttpGet]
        public async Task<IActionResult> Delete([FromQuery] Guid id)
        {
            try
            {
                var data = await _context.Campaigns.FindAsync(id);
                if (data == null)
                    return Json(new
                    {
                        success = false,
                        message = BusinessConstant.NotFoundMessage,
                        error = BusinessConstant.NotFound
                    });
                _context.Campaigns.Remove(data);
                await _context.SaveChangesAsync();

                await _redis.ClearCache($"{BusinessConstant.Campaign_Redis}_{BusinessConstant.Campaign_Redis}");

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

        [HttpGet]
        public async Task<IActionResult> SurveyTreeInfo()
        {
            var tags = await GetDataRedisExtension.CampaignRedisData(_context, _redis);

            var data = tags.Select(x => new { id = x.CampaignId, name = x.CampaignName }).ToList();
            return Json(data);
        }
    }
}

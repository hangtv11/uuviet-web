using DuringTest;
using DuringTest.Common.Extension;

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using Newtonsoft.Json;

using Org.BouncyCastle.Asn1.Ocsp;

using UuViet.Dtos;
using UuViet.Entity.Postgres;
using UuViet.Enums;
using UuViet.Extension;
using UuViet.Models;

namespace UuViet.Areas.Admin.Controllers
{
    [Area("admin")]
    public class ReportController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IRedisService _redis;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ReportController(AppDbContext context, IRedisService redis, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _redis = redis;
            _httpContextAccessor = httpContextAccessor;
        }

        public ActionResult Customer()
        {
            var user = _httpContextAccessor.HttpContext?.Session.GetString("UserSession");
            if (user == null)//chưa login -> seccsion là null
            {
                return Redirect("/admin/login");
            }
            return View();
        }
        public ActionResult Scholarship()
        {
            var user = _httpContextAccessor.HttpContext?.Session.GetString("UserSession");
            if (user == null)//chưa login -> seccsion là null
            {
                return Redirect("/admin/login");
            }
            return View();
        }
        public ActionResult Campaign()
        {
            var user = _httpContextAccessor.HttpContext?.Session.GetString("UserSession");
            if (user == null)//chưa login -> seccsion là null
            {
                return Redirect("/admin/login");
            }
            return View();
        }
        public ActionResult TopView()
        {
            var user = _httpContextAccessor.HttpContext?.Session.GetString("UserSession");
            if (user == null)//chưa login -> seccsion là null
            {
                return Redirect("/admin/login");
            }
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetDataChar()
        {
            var categories = await GetDataRedisExtension.CategoryRedisData(_context, _redis);

            var data_raw = await GetDataRedisExtension.ReportRegisterRedisData(_context, _redis);

            var data = ExtensionQueryDataBase.GetScholarshipTree(categories, "96");

            var data_char = data.Where(x => x.Root != "0").Select((item, index) => new DataCharResDto()
            {
                name = item.CategoryTitle,
                fill = index.RenderColorChar(),
                value = data_raw.Where(x => x.ListCategory.Any(z => z == item.Id)).Count()
            });

            return Json(data_char);
        }

        [HttpGet]
        public async Task<IActionResult> GetDataCharCustomer()
        {
            var data_raw = await GetDataRedisExtension.ReportRegisterRedisData(_context, _redis);

            var dataList = Enum.GetValues(typeof(CustomerReportEnum))
                               .Cast<CustomerReportEnum>()
                               .Select((item, index) => new DataCharResDto
                               {
                                   value = data_raw.Count(x => x.Status == item),
                                   name = item.GetCustomerDescription(),
                                   fill = index.RenderColorChar()
                               })
                               .ToList();

            return Json(dataList);
        }

        [HttpGet]
        public async Task<IActionResult> GetDataCharCampaign()
        {


            var campaigns = await GetDataRedisExtension.CampaignRedisData(_context, _redis);
            var customer_report = await GetDataRedisExtension.ReportRegisterRedisData(_context, _redis);

            var dataList = campaigns.Select((item, index) => new DataCharResDto()
            {
                name = item.CampaignName,
                fill = index.RenderColorChar(),
                value = customer_report.Count(x => x.CampaignId == item.CampaignId)
            }).ToList();

            return Json(dataList);
        }

        [HttpPost]
        public async Task<IActionResult> GetDataCustomerReport([FromBody] RequestAdminDto request)
        {
            try
            {
                var campaigns = await GetDataRedisExtension.CampaignRedisData(_context, _redis);
                var customer_report = await GetDataRedisExtension.ReportRegisterRedisData(_context, _redis);
                var categories = await GetDataRedisExtension.CategoryRedisData(_context, _redis);

                if (request == null) request = new RequestAdminDto();

                request.index = request.index == 0 ? 1 : request.index;

                var dic_campaign = campaigns.ToDictionary(x => x.CampaignId, z => z.CampaignName);
                var dic_campaign_date = campaigns.ToDictionary(x => x.CampaignId, z => z.CreatedAt.DateTimeNullToFullTimeString());
                var dic_category = categories.ToDictionary(x => x.Id, z => z.CategoryTitle);
                var all_data = customer_report.OrderBy(x => x.CreatedAt ?? DateTime.Now).ToList();

                var data = all_data.Skip((request.index - 1) * request.page_size).Take(request.page_size)
                                   .Select((item, idx) => new
                                   {
                                       stt = (request.index - 1) * request.page_size + idx + 1,
                                       categoryName = dic_category.GetValueOrDefault(item.Category, ""),
                                       campaignName = dic_campaign.GetValueOrDefault(item.CampaignId ?? Guid.NewGuid(), ""),
                                       createdAt = dic_campaign_date.GetValueOrDefault(item.CampaignId ?? Guid.NewGuid(), ""),
                                       customerName = item.UserName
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

        [HttpGet]
        public async Task<IActionResult> GetDataTopNewsChar(int index)
        {

            var data_raw = await GetDataRedisExtension.NewsRedisData(_context, _redis);
            var categories = await GetDataRedisExtension.CategoryRedisData(_context, _redis);


            var dic_category = categories.ToDictionary(x => x.Id, z => z.CategoryTitle);
            var all_data = data_raw.OrderByDescending(x => x.Priority.HasValue)
                                   .ThenByDescending(x => x.Priority).ToList();

           
            var data = all_data.Skip((index - 1) * 10).Take(10)
                               .Select((item, idx) => new NewsAdminResDto()
                               {
                                   title = item.Title,
                                   category = string.Format(", ", item.ListCategory.Select(x => dic_category.GetValueOrDefault(x, string.Empty)).ToList()),
                                   views = 1000 - (idx * 11),
                                   slug = item.Slug
                               }).ToList();

            return Json(new
            {
                total = all_data.Count,
                thong_tin = data
            });

        }

        [HttpGet]
        public async Task<IActionResult> GetDataCharCustomer30()
        {
            var data_raw = await GetDataRedisExtension.ReportRegisterRedisData(_context, _redis);

            var dataList = Enum.GetValues(typeof(CustomerReportEnum))
                               .Cast<CustomerReportEnum>()
                               .Select((item, index) => new DataCharResDto
                               {
                                   value = data_raw.Count(x => x.Status == item),
                                   name = item.GetCustomerDescription(),
                                   fill = index.RenderColorChar()
                               })
                               .ToList();

            return Json(dataList);
        }
    }

    public class DataCharResDto
    {
        public int value { get; set; }
        public string name { get; set; }
        public string fill { get; set; }
    }
}

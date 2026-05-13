using DuringTest;
using DuringTest.Common.Extension;

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using Newtonsoft.Json;

using Org.BouncyCastle.Asn1.X509;

using StackExchange.Redis;

using UuViet.Dtos;
using UuViet.Entity.Postgres;
using UuViet.Extension;
using UuViet.Models;

namespace UuViet.Controllers
{
    public class ScholarshipController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IRedisService _redisService;
        private readonly IBreadcrumbService _breadcrumb;

        public ScholarshipController(AppDbContext context, IRedisService redisService, IBreadcrumbService breadcrumb)
        {
            _context = context;
            _redisService = redisService;
            _breadcrumb = breadcrumb;
        }

        public IActionResult Index()
        {
            _breadcrumb.SetRoot();
            _breadcrumb.SetController("Scholarship", "Học bổng");
            return View();
        }
        public IActionResult GoToDetail(string slug)
        {
            var breadcrumbData = new List<BreadcrumbModel>
            {
                new BreadcrumbModel("Trang chủ", "/"),
                new BreadcrumbModel("Học bổng", "/Scholarship")
            };

            TempData["Breadcrumb"] = System.Text.Json.JsonSerializer.Serialize(breadcrumbData);

            return RedirectToAction("Details", "CommonShow", new { request = slug });
        }

        public async Task<IActionResult> Details([FromQuery] string request)
        {
            var data = await _context.News.FirstOrDefaultAsync(x => x.Slug == request);
            if (data != null)
            {
                ViewData["Title"] = data.Title;
                var toc_detail = TocHelper.Generate(data.Content);
                var result = new ResultDetailDto()
                {
                    content = toc_detail.content,
                    id = data.NewsId,
                    image = data.FeaturedImage,
                    title = data.Title,
                    created = data.CreatedAt.DateTimeNullToFullTimeString(),
                    toc = toc_detail.toc
                };

                return View(result);
            }
            return NotFound();
        }

        [HttpPost]
        public async Task<IActionResult> GetData([FromBody] RequestDto request)
        {
            try
            {
                var data_raw = await GetDataRedisExtension.NewsRedisData(_context, _redisService); ;
                var categories = await GetDataRedisExtension.CategoryRedisData(_context, _redisService);
                var program_scholarship_raw = await GetDataRedisExtension.ProgramScholarshipRedisData(_context, _redisService);
                var program_scholarship = program_scholarship_raw.Where(x => x.Type == Enums.ProgramScholarshipsTypeEnum.Scholarship).ToList();
       
                if (request == null) request = new RequestDto();

                if (request.program.HasValue)
                    program_scholarship = program_scholarship.Where(x => x.Id == request.program).ToList();

                if (!request.region.IsNullOrEmpty())
                    program_scholarship = program_scholarship.Where(x => x.Region == request.region).ToList();

                var category_id = program_scholarship.Select(x => x.Category).ToList();

                var information = data_raw.Where(x => x.ListCategory.Any(z => category_id.Contains(z)));
                var infor_get = information.OrderByDescending(x => x.Priority).Select(x => new ResultDetailDto()
                {
                    //address = x.Address ?? "Đài Bă",
                    //program = x.Program ?? "Cử nhân",
                    //support = x.Support ?? "100% học phí",
                    address = GetInfomation(x.Category, program_scholarship, categories, "address"),
                    program = GetInfomation(x.Category, program_scholarship, categories, "program"),
                    support = GetInfomation(x.Category, program_scholarship, categories, "support"),
                    path = x.FeaturedImage ?? "",
                    end_date = GetInfomation(x.Category, program_scholarship, categories, "enddate"),
                    title = x.Title ?? "",
                    id = x.NewsId,
                    slug = x.Slug,
                    from = "scholarship"
                }).Skip((request.index - 1) * request.page_size).Take(request.page_size).ToList();

                var total = information.Count();
                return Json(new { request.index, request.page_size, total, thong_tin = infor_get });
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

        public static string GetInfomation(string id, List<ProgramScholarships> data, List<Categories> category, string type)
        {
            var category_id = id.Split(",").Select(x => x.Trim()).ToList();
            var data_info = data.Where(x => category_id.Contains(x.Category)).FirstOrDefault();

            var dataInfo = data.FirstOrDefault(x => category_id.Contains(x.Category));

            if (dataInfo == null)
                return string.Empty;

            return type switch
            {
                "address" => category.FirstOrDefault(x => x.Id == dataInfo.Region)?.CategoryTitle ?? "Đài Bắc",
                "program" => dataInfo.DegreeLevel.GetMajorDescription() ?? string.Empty,
                "support" => dataInfo.SupportAmount ?? string.Empty,
                "enddate" => dataInfo.Deadline.DateTimeNullToFullTimeString(),
                _ => string.Empty
            };
        }

        [HttpGet]
        public async Task<IActionResult> ListRegion()
        {
            var categories = await GetDataRedisExtension.CategoryRedisData(_context, _redisService);
            var cate_region = categories.Where(x => x.Root == "74").Select(x => x.Id).ToList();

            var data = categories.Where(x => cate_region.Contains(x.Root)).Select(x => new { id = x.Id, name = x.CategoryTitle }).ToList();
            return Json(data);
        }
        [HttpGet]
        public async Task<IActionResult> ListProgram()
        {
            var data_raw = await GetDataRedisExtension.ProgramScholarshipRedisData(_context, _redisService);

            var data = data_raw.Where(x => x.Type == Enums.ProgramScholarshipsTypeEnum.Scholarship).Select(x => new { id = x.Id, name = x.Title }).ToList();
            return Json(data);
        }
    }
}

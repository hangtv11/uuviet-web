using System.Xml.Linq;

using DuringTest;
using DuringTest.Common.Extension;

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;

using Org.BouncyCastle.Crypto;

using UuViet.Dtos;
using UuViet.Entity.Postgres;
using UuViet.Extension;
using UuViet.Models;

namespace UuViet.Controllers
{
    public class CommonShowController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IRedisService _redis;
        private readonly IBreadcrumbService _breadcrumb;

        public CommonShowController(AppDbContext context, IBreadcrumbService breadcrumb, IRedisService redis)
        {
            _context = context;
            _breadcrumb = breadcrumb;
            _redis = redis;
        }

        public ActionResult Index(string result) => View();
        public ActionResult Sumary() => View();

        [HttpPost]
        public async Task<IActionResult> AllData([FromBody] RequestDto request)
        {
            try
            {
                var category = await _context.Categories.FirstOrDefaultAsync(x => x.Slug == request.name);
                if (category == null) return Json(new { });

                var data = (await _context.News.ToListAsync()).Where(x => x.ListCategory.Any(z => z == category.Id));
                var infor_get = data.Select(x => new ResultDetailDto()
                {
                    address = x.Address ?? "",
                    program = x.Program ?? "",
                    support = x.Support ?? "",
                    path = x.FeaturedImage ?? "",
                    title = x.Title ?? "",
                    id = x.NewsId,
                    created = x.CreatedAt.ConvertDateToString(),
                    excerpt = x.Excerpt
                }).Skip((request.index - 1) * request.page_size).Take(request.index * request.page_size).ToList();
                return Json(new { request.index, request.page_size, total = infor_get.Count, thong_tin = infor_get });
            }
            catch (Exception e)
            {
                return Json(new
                {
                    success = false,
                    message = "lấy lại dữ liệu",
                    error = e.Message
                });
            }

        }

        [HttpGet]
        public async Task<IActionResult> GetDataMenu()
        {
            try
            {
                var root_data = await _context.Categories.OrderBy(x => x.STT).ToListAsync();

                var data = root_data.Where(x => x.Type != null && x.Root == "0").Select(x => new DataMenuResDto()
                {
                    id = x.Id,
                    slug = x.Slug,
                    title = x.CategoryTitle,
                    child = root_data.Where(z => x.Root == x.Id).Select(c => new DataMenuResDto()
                    {
                        id = c.Id,
                        slug = c.Slug,
                        title = c.CategoryTitle
                    }).ToList()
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

        public async Task<IActionResult> Details([FromQuery] string request, string from)
        {
            var data = await _context.News.FirstOrDefaultAsync(x => x.Slug == request);
            var data_tag = await GetDataRedisExtension.TagsRedisData(_context, _redis);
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
                    toc = toc_detail.toc,
                    from = from,
                    tags = DefineTagInfo(data.ListTag, data_tag)
                };

                _breadcrumb.Clear();
                var map = new Dictionary<string, BreadcrumbModel>
                {
                    { "school", new BreadcrumbModel("Trường học", "/School") },
                    { "handbook", new BreadcrumbModel("Cẩm nang", "/HandBook") },
                    { "service", new BreadcrumbModel("Dịch vụ", "/Service") },
                    { "scholarship", new BreadcrumbModel("Học bổng", "/Scholarship") },
                    { "commonshow", new BreadcrumbModel("Tìm kiếm nâng cao", "/CommonShow") }
                };
                _breadcrumb.Add("Trang chủ", "/");
                if (from.IsNullOrEmpty() || !map.ContainsKey(from))
                {
                    _breadcrumb.Add("Học bổng", "/Scholarship");
                }
                else
                {
                    _breadcrumb.Add(map[from].Title, map[from].Url);
                }
                _breadcrumb.Add(data.Title);
                return View(result);
            }
            return NotFound();
        }
        private List<TagDetail> DefineTagInfo(List<string> ids, List<Tags> tags)
        {
        
            if (ids == null || tags == null || ids.Count == 0)
                return new List<TagDetail>();

            // Convert sang HashSet để lookup nhanh O(1)
            var idSet = new HashSet<string>(ids);

            var result = tags
                .Where(t => idSet.Contains(t.Id)) // match theo id
                .Select(t => new TagDetail
                {
                    tag = t.Id,
                    title = t.Name
                })
                .ToList();
            return result;
        }

    }

    public class DataMenuResDto
    {
        public string id { get; set; }
        public string slug { get; set; }
        public string title { get; set; }
        public List<DataMenuResDto> child { get; set; } = new List<DataMenuResDto>();
    }
}
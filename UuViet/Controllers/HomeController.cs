using DuringTest;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System.Data;
using System.Threading.Tasks;
using UuViet.Dtos;
using UuViet.Extension;

namespace UuViet.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IRedisService _redis;

        public HomeController(AppDbContext context, IRedisService redis)
        {
            _context = context;
            _redis = redis;
        }

        public IActionResult Index()
        {
            ViewBag.OpenModal = HttpContext.Session.GetBool("OpenModal");
            ViewBag.ContactCode = HttpContext.Session.GetString("ContactCode");
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetPartnerSchools()
        {
            try
            {
                var schools = await _context.Schools
                .Where(s => s.Status == true)
                .OrderBy(s => s.SchoolName)
                .Take(5)
                .Select(s => new
                {
                    id = s.SchoolId,
                    name = s.SchoolName,
                    nameEn = s.SchoolNameEn,
                    logo = $"https://placehold.co/150x60/cccccc/333333?text={s.SchoolName.Replace(" ", "+")}",
                    website = s.Website,
                    ranking = s.RankingNational,
                    city = s.City
                })
                .ToListAsync();

                return Json(schools);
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
        public async Task<IActionResult> GetRelatedInfo(Guid id)
        {
            var data_raw = await GetDataRedisExtension.NewsRedisData(_context, _redis);

            var news = data_raw.FirstOrDefault(x => x.NewsId == id);
            var lst_cate = new List<string>();
            var lst_tag = new List<string>();
            if (news != null)
            {
                lst_cate = news.ListCategory;
                lst_tag = news.ListTag;
            }

            var data = data_raw.Where(x => x.NewsId != id && (x.ListCategory.Any(c => lst_cate.Contains(c)) 
                                        || x.ListTag.Any(t => lst_tag.Contains(t)))).OrderByDescending(x => x.Priority)
                .Select(x => new
                {
                    id = x.NewsId,
                    title = x.Title,
                    description = x.Excerpt,
                    imageUrl = x.FeaturedImage,
                    slug = x.Slug
                }).Take(5).ToList();


            if (data.Count < 5)
            {
                var existedIds = data.Select(x => x.id).ToList();
                var more = data_raw
                    .Where(x => x.NewsId != id && !existedIds.Contains(x.NewsId))
                    .OrderByDescending(x => x.Priority).Select(x => new
                    {
                        id = x.NewsId,
                        title = x.Title,
                        description = x.Excerpt,
                        imageUrl = x.FeaturedImage,
                        slug = x.Slug
                    })
                    .Take(5 - data.Count);

                data.AddRange(more);
            }
            return Ok(data);
        }

        [HttpGet]
        public IActionResult GetHomeConfig()
        {
            var data = _context.HomeConfigs.FirstOrDefault();

            if (data == null)
                return Json(new HomeConfigDto());

            return Json(JsonConvert.DeserializeObject<HomeConfigDto>(data.ConfigJson));
            //return Json(data.ConfigJson);
        }

    }
}

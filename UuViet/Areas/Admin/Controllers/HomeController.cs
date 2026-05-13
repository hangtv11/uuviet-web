using DuringTest;

using Microsoft.AspNetCore.Mvc;

using UuViet.Extension;

namespace UuViet.Areas.Admin.Controllers
{
    [Area("admin")]
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IRedisService _redis;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public HomeController(AppDbContext context, IRedisService redis, IHttpContextAccessor httpContextAccessor)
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
        public async Task<IActionResult> ListRegion()
        {
            var categories = await GetDataRedisExtension.CategoryRedisData(_context, _redis);
            var cate_region = categories.Where(x => x.Root == "74").Select(x => x.Id).ToList();

            var data = categories.Where(x => cate_region.Contains(x.Root)).Select(x => new { id = x.Id, name = x.CategoryTitle }).ToList();
            return Json(data);
        }
    }
}

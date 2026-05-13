using DuringTest;

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

using UuViet.Dtos;
using UuViet.Entity.Postgres;

namespace UuViet.Areas.Admin.Controllers
{
    [Area("admin")]
    public class HomePageConfigController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IRedisService _redis;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public HomePageConfigController(AppDbContext context, IRedisService redis, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _redis = redis;
            _httpContextAccessor = httpContextAccessor;
        }

        public IActionResult Index() => View();
        [HttpGet]
        public IActionResult Get()
        {
            var data = _context.HomeConfigs.FirstOrDefault();

            if (data == null)
                return Json(new HomeConfigDto());

            return Json(JsonConvert.DeserializeObject<HomeConfigDto>(data.ConfigJson));
            //return Json(data.ConfigJson);
        }

        [HttpPost]
        public async Task<IActionResult> Save([FromBody] HomeConfigDto model)
        {
            var json = JsonConvert.SerializeObject(model);

            var existing = await _context.HomeConfigs.FirstOrDefaultAsync();

            if (existing == null)
            {
                var entity = new HomeConfig
                {
                    Id = Guid.NewGuid(),
                    ConfigJson = json,
                    UpdatedAt = DateTime.Now.ToUniversalTime()
                };

                _context.HomeConfigs.Add(entity);
            }
            else
            {
                existing.ConfigJson = json;
                existing.UpdatedAt = DateTime.Now.ToUniversalTime();
            }
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {

                throw;
            }
            

            return Ok(new { success = true });
        }
    }

}

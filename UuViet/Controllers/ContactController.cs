using DuringTest;
using DuringTest.Common.Extension;

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using System.Threading.Tasks;

using UuViet.Entity.Postgres;
using UuViet.Extension;
using UuViet.Models;

namespace UuViet.Controllers
{
    public class ContactController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IRedisService _redis;
        public ContactController(AppDbContext context, IRedisService redis)
        {
            _context = context;
            _redis = redis;
        }

        public IActionResult Index(string code)
        {
            // (Optional) validate id / code
            if (string.IsNullOrEmpty(code))
            {
                return RedirectToAction("Index", "Home");
            }

            // Lưu vào Session (giữ cho đến khi thay đổi)
            HttpContext.Session.SetString("ContactCode", code);
            HttpContext.Session.SetBool("OpenModal", true);

            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        public async Task<IActionResult> SaveContact([FromBody] ContactRequestDto model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest("Dữ liệu không hợp lệ");
            }
            var code = HttpContext.Session.GetString("ContactCode");
            
            var campaign = new Campaign();
            if (code.IsNullOrEmpty())
                campaign = await _context.Campaigns.Where(x => x.Code == "Website").FirstOrDefaultAsync();
            else
            {
                code = code.Replace(" ", "+");
                campaign = await _context.Campaigns.Where(x => x.CodeHmac == code).FirstOrDefaultAsync();

                if (campaign == null)
                    campaign = await _context.Campaigns.Where(x => x.Code == "Website").FirstOrDefaultAsync();
            }
            await _context.ReportRegisters.AddAsync(new Entity.Postgres.ReportRegister()
            {
                ReportId = Guid.NewGuid(),
                Code = GenCodeReport(campaign?.Code),
                Category = model.Service,
                CampaignId = campaign?.CampaignId,
                UserName = model.FullName,
                Address = model.Address,
                Phone = model.ContactInfo,
                Status = Enums.CustomerReportEnum.ChoLienHe
            });

            await _context.SaveChangesAsync();
            await _redis.ClearCache($"{BusinessConstant.Redis_Root}_{BusinessConstant.CustomerReport_Redis}");

            return Ok(new { success = true });
        }


        [HttpPost]
        public async Task<IActionResult> Clear()
        {

            await _redis.ClearMatchKey($"{BusinessConstant.Redis_Root}");

            return Ok(new { success = true });
        }
        public static string GenCodeReport(string code)
        {
            var random = new Random();
            int number = random.Next(1, 1000000);
            return $"{code}_{number}";

        }
    }
}
public class ContactRequestDto
{
    public string FullName { get; set; }
    public string ContactInfo { get; set; }
    public string Address { get; set; }
    public string Service { get; set; }
}
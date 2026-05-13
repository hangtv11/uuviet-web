using System.Security.Claims;

using DuringTest.Common.Extension;

using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using Newtonsoft.Json;


namespace DuringTest.Areas.Admin.Controllers
{
    [Area("admin")]
    public class LoginController : Controller
    {
        private readonly AppDbContext _context;

        public LoginController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(string username, string password, bool remember)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                ViewBag.Error = "Vui lòng nhập đầy đủ thông tin!";
                return View();
            }
            var user = await _context.Users.Where(x => x.Username == username && x.PasswordHash == password).FirstOrDefaultAsync();


            if (user != null)
            {
                var lstMenuIds = await _context.RoleMenus.Where(x => x.RoleId == user.Role).Select(x => x.MenuId).ToListAsync();
                var lstMenuTitle = await _context.MenuConfigs.Where(x => lstMenuIds.Contains(x.MenuId)).Select(x => x.Code).ToListAsync();
                HttpContext.Session.SetString("UserSession", JsonConvert.SerializeObject(user));

                var claims = new List<Claim>{
                        new Claim(ClaimTypes.Name, user.FullName),
                        new Claim(ClaimTypes.UserData, user.Username),
                        new Claim(ClaimTypes.Email, user.Email),
                    };

                foreach (var r in lstMenuTitle)
                    claims.Add(new Claim(ClaimTypes.Role, r));

                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);
                var authProperties = new AuthenticationProperties
                {
                    IsPersistent = remember,
                    ExpiresUtc = remember ? DateTimeOffset.UtcNow.AddDays(7) : DateTimeOffset.UtcNow.AddHours(1)
                };
                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, claimsPrincipal, authProperties);

                return Redirect("/admin/home");
            }
            ViewBag.Error = "Thông tin tài khoản hoặc mật khẩu không chính xác!";
            return View();
        }

        public async Task<IActionResult> Logout()
        {
            // Clear cookie authentication
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            // Clear session
            HttpContext.Session.Clear();

            // Redirect về trang login
            return Redirect("/admin/home");
        }

        [HttpPost]
        public async Task<IActionResult> Update([FromBody] UpdateProfileDto model)
        {
            if (string.IsNullOrEmpty(model.FullName) || string.IsNullOrEmpty(model.Email))
                return Json(new { success = false, message = "Dữ liệu không hợp lệ" });

            string username = User.FindFirst(ClaimTypes.UserData)?.Value;
            var user = await _context.Users.FirstOrDefaultAsync(x => x.Username == username);
            if (user == null)
                return Json(new { success = false, message = "User không tồn tại" });

            // Update DB
            user.FullName = model.FullName;
            user.Email = model.Email;

            await _context.SaveChangesAsync();


            var lstMenuIds = await _context.RoleMenus.Where(x => x.RoleId == user.Role).Select(x => x.MenuId).ToListAsync();
            var lstMenuTitle = await _context.MenuConfigs.Where(x => lstMenuIds.Contains(x.MenuId)).Select(x => x.Code).ToListAsync();
            HttpContext.Session.SetString("UserSession", JsonConvert.SerializeObject(user));
            var claims = new List<Claim>{
                        new Claim(ClaimTypes.Name, user.FullName),
                        new Claim(ClaimTypes.UserData, user.Username),
                        new Claim(ClaimTypes.Email, user.Email),
                    };
            foreach (var r in lstMenuTitle)
                claims.Add(new Claim(ClaimTypes.Role, r));

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);
            var authProperties = new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = DateTimeOffset.UtcNow.AddDays(7)
            };
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, claimsPrincipal, authProperties);
            return Json(new { success = true });
        }

    }
    public class UpdateProfileDto
    {
        public string FullName { get; set; }
        public string Email { get; set; }
    }
}

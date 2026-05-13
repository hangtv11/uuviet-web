using System.Text.Json;

using DuringTest;
using DuringTest.Common.Extension;

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


using StackExchange.Redis;

using UuViet.Dtos;
using UuViet.Entity.Postgres;
using UuViet.Enums;
using UuViet.Extension;
using UuViet.Models;

namespace UuViet.Areas.Admin.Controllers
{
    [Area("admin")]
    public class UserConfigController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IRedisService _redis;

        public UserConfigController(AppDbContext context, IHttpContextAccessor httpContextAccessor, IRedisService redis)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
            _redis = redis;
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
        //public ActionResult Index() => View();
        public ActionResult Role()
        {
            var user = _httpContextAccessor.HttpContext?.Session.GetString("UserSession");
            if (user == null)//chưa login -> seccsion là null
            {
                return Redirect("/admin/login");
            }
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Roles([FromQuery] Guid id)
        {
            var data_raw = await GetDataRedisExtension.RoleConfigRedisData(_context, _redis);

            var data = data_raw.Select(x => new { id = x.RoleId, name = x.Title }).ToList();
            return Json(data);
        }

        [HttpGet]
        public async Task<IActionResult> Menus([FromQuery] Guid id)
        {
            var data_raw = await GetDataRedisExtension.MenuConfigRedisData(_context, _redis);

            var data = data_raw.Select(x => new { id = x.MenuId, name = x.Title }).ToList();
            return Json(data);
        }
        [HttpPost]
        public async Task<IActionResult> GetData([FromBody] RequestAdminDto request)
        {
            try
            {
                var data_raw = await GetDataRedisExtension.UserConfigRedisData(_context, _redis);
                var data_role = await GetDataRedisExtension.RoleConfigRedisData(_context, _redis);

                if (request == null) request = new RequestAdminDto();

                if (!request.keyword.IsNullOrEmpty())
                {
                    request.keyword = request.keyword.ToLower();
                    data_raw = data_raw.Where(x => x.FullName.ToLower().Contains(request.keyword)).ToList();
                }

                var role_dic = data_role.ToDictionary(x => x.RoleId, z => z.Title);

                request.index = request.index == 0 ? 1 : request.index;

                var data = data_raw.Skip((request.index - 1) * request.page_size).Take(request.page_size)
                                   .Select((item, idx) => new UserConfigResDto()
                                   {
                                       stt = (request.index - 1) * request.page_size + idx + 1,
                                       status = item.Status.GetActiveStatusDescription(),
                                       username = item.Username,
                                       fullname = item.FullName,
                                       role = role_dic.GetValueOrDefault(item.Role ?? new Guid(), string.Empty),
                                       id = item.UserId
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
        public async Task<IActionResult> GetDataRole([FromBody] RequestAdminDto request)
        {
            try
            {
                if (request == null) request = new RequestAdminDto();
                var data_raw = await GetDataRedisExtension.RoleConfigRedisData(_context, _redis);
                var menu_data = await GetDataRedisExtension.MenuConfigRedisData(_context, _redis);
                var role_menu = await GetDataRedisExtension.RoleMenuRedisData(_context, _redis);

                var menu_dic = menu_data.ToDictionary(x => x.MenuId, z => z.Title);

                role_menu.ForEach(x =>
                {
                    x.MenuName = menu_dic.GetValueOrDefault(x.MenuId, string.Empty);
                });

                if (!request.keyword.IsNullOrEmpty())
                {
                    request.keyword = request.keyword.ToLower();
                    data_raw = data_raw.Where(x => x.Title.ToLower().Contains(request.keyword)).ToList();
                }

                request.index = request.index == 0 ? 1 : request.index;

                var data = data_raw.Skip((request.index - 1) * request.page_size).Take(request.page_size)
                                   .Select((item, idx) => new MenuConfigResDto()
                                   {
                                       stt = (request.index - 1) * request.page_size + idx + 1,
                                       id = item.RoleId,
                                       title = item.Title,
                                       menuname = string.Join(";", role_menu.Where(z => z.RoleId == item.RoleId).Select(z => z.MenuName)),
                                       createdby = item.CreatedBy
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
        [HttpGet]
        public async Task<IActionResult> Details([FromQuery] Guid id)
        {
            var data = await _context.Users.FindAsync(id);
            if (data == null)
                return Json(new
                {
                    success = false,
                    message = "lấy lại dữ liệu",
                });
            return Json(data);
        }
        [HttpGet]
        public async Task<IActionResult> DetailsRole([FromQuery] Guid id)
        {
            var data = await _context.RoleConfigs.FindAsync(id);
            if (data == null)
                return Json(new
                {
                    success = false,
                    message = "lấy lại dữ liệu",
                });
            return Json(data);
        }
        [HttpPost]
        public async Task<IActionResult> Save([FromForm] UserConfigReqDto request)
        {
            try
            {
                string imageFileName = string.Empty;

                if (request.userid.HasValue)
                {
                    var find_old = await _context.Users.FindAsync(request.userid);
                    if (find_old == null) return Json(new
                    {
                        success = false,
                        message = "Không tìm thấy dữ liệu",
                        error = BusinessConstant.NotFound
                    });

                    find_old.FullName = request.fullname;
                    find_old.PasswordHash = StringExtension.CreateHMAC(request.password);
                    find_old.Status = request.status;
                    find_old.UpdatedAt = DateTime.Now.ToUniversalTime();
                    find_old.Role = request.role;
                    _context.Users.Update(find_old);
                }
                else
                {

                    await _context.Users.AddAsync(new Users()
                    {
                        UserId = Guid.NewGuid(),
                        Username = request.username,
                        FullName = request.fullname,
                        Role = request.role,
                        PasswordHash = StringExtension.CreateHMAC(request.password),
                        Status = request.status,
                    });
                }
                await _context.SaveChangesAsync();
                // Xóa cache
                await _redis.ClearCache($"{BusinessConstant.Redis_Root}_{BusinessConstant.UserConfig}");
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

        [HttpPost]
        public async Task<IActionResult> SaveRole([FromForm] RoleConfigReqDto request)
        {
            try
            {
                string imageFileName = string.Empty;
                Guid guid;
                if (request.roleid.HasValue)
                {
                    guid = request.roleid.Value;
                    var find_old = await _context.RoleConfigs.FindAsync(request.roleid);
                    if (find_old == null) return Json(new
                    {
                        success = false,
                        message = "Không tìm thấy dữ liệu",
                        error = BusinessConstant.NotFound
                    });
                    var data_mapping = await _context.RoleMenus.Where(x => x.RoleId == request.roleid).ToListAsync();
                    _context.RoleMenus.RemoveRange(data_mapping);

                    find_old.Title = request.title;
                    find_old.UpdatedAt = DateTime.Now.ToUniversalTime();
                    _context.RoleConfigs.Update(find_old);
                }
                else
                {
                    guid = Guid.NewGuid();
                    await _context.RoleConfigs.AddAsync(new RoleConfig()
                    {
                        RoleId = guid,
                        Title = request.title,
                        CreatedBy = User.Identity.Name,
                        CreatedAt = DateTime.Now.ToUniversalTime()
                    });
                }

                #region Thêm mapping giữa role va menu
                var data_add = new List<RoleMenu>();

                List<Guid> guidList = JsonSerializer.Deserialize<List<Guid>>(request.category);
                foreach (var item in guidList)
                {
                    data_add.Add(new RoleMenu()
                    {
                        RoleId = guid,
                        MenuId = item
                    });
                }

                await _context.RoleMenus.AddRangeAsync(data_add);
                #endregion

                await _context.SaveChangesAsync();
                // Xóa cache
                await _redis.ClearCache($"{BusinessConstant.Redis_Root}_{BusinessConstant.RoleConfig}");
                await _redis.ClearCache($"{BusinessConstant.Redis_Root}_{BusinessConstant.RoleMenu}");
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

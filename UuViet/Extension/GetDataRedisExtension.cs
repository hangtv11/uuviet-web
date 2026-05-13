using DuringTest;
using DuringTest.Common.Extension;

using Microsoft.EntityFrameworkCore;

using Newtonsoft.Json;

using UuViet.Entity.Postgres;
using UuViet.Models;

namespace UuViet.Extension
{
    public class GetDataRedisExtension
    {
        public static async Task<List<Categories>> CategoryRedisData(AppDbContext _context, IRedisService _redis)
        {
            var data_raw = new List<Categories>();
            var json = await _redis.ReadData($"{BusinessConstant.Redis_Root}_{BusinessConstant.Categories_Redis}");
            if (json.IsNullOrEmpty() || json == "[]")
            {
                data_raw = await _context.Categories.ToListAsync();

                // Lưu dữ liệu vào redis
                await _redis.SaveData($"{BusinessConstant.Redis_Root}_{BusinessConstant.Categories_Redis}", JsonConvert.SerializeObject(data_raw));
            }
            else
                data_raw = JsonConvert.DeserializeObject<List<Categories>>(json);

            return data_raw;
        }

        public static async Task<List<News>> NewsRedisData(AppDbContext _context, IRedisService _redis)
        {
            var data_raw = new List<News>();
            var json = await _redis.ReadData($"{BusinessConstant.Redis_Root}_{BusinessConstant.News_Redis}");
            if (json.IsNullOrEmpty() || json == "[]")
            {
                data_raw = await _context.News.Where(x => x.Status != Enums.ContentStatusEnum.Delete).ToListAsync();

                // Lưu dữ liệu vào redis
                await _redis.SaveData($"{BusinessConstant.Redis_Root}_{BusinessConstant.News_Redis}", JsonConvert.SerializeObject(data_raw));
            }
            else
                data_raw = JsonConvert.DeserializeObject<List<News>>(json);

            return data_raw;
        }
        public static async Task<List<Campaign>> CampaignRedisData(AppDbContext _context, IRedisService _redis)
        {
            var data_raw = new List<Campaign>();
            var json = await _redis.ReadData($"{BusinessConstant.Redis_Root}_{BusinessConstant.Campaign_Redis}");
            if (json.IsNullOrEmpty() || json == "[]")
            {
                data_raw = await _context.Campaigns.ToListAsync();

                // Lưu dữ liệu vào redis
                await _redis.SaveData($"{BusinessConstant.Redis_Root}_{BusinessConstant.Campaign_Redis}", JsonConvert.SerializeObject(data_raw));
            }
            else
                data_raw = JsonConvert.DeserializeObject<List<Campaign>>(json);

            return data_raw;
        }
        public static async Task<List<Users>> UsersRedisData(AppDbContext _context, IRedisService _redis)
        {
            var data_raw = new List<Users>();
            var json = await _redis.ReadData($"{BusinessConstant.Redis_Root}_{BusinessConstant.Users_Redis}");
            if (json.IsNullOrEmpty() || json == "[]")
            {
                data_raw = await _context.Users.ToListAsync();

                // Lưu dữ liệu vào redis
                await _redis.SaveData($"{BusinessConstant.Redis_Root}_{BusinessConstant.Users_Redis}", JsonConvert.SerializeObject(data_raw));
            }
            else
                data_raw = JsonConvert.DeserializeObject<List<Users>>(json);

            return data_raw;
        }
        public static async Task<List<ReportRegister>> ReportRegisterRedisData(AppDbContext _context, IRedisService _redis)
        {
            var data_raw = new List<ReportRegister>();
            var json = await _redis.ReadData($"{BusinessConstant.Redis_Root}_{BusinessConstant.CustomerReport_Redis}");
            if (json.IsNullOrEmpty() || json == "[]")
            {
                data_raw = await _context.ReportRegisters.ToListAsync();

                // Lưu dữ liệu vào redis
                await _redis.SaveData($"{BusinessConstant.Redis_Root}_{BusinessConstant.CustomerReport_Redis}", JsonConvert.SerializeObject(data_raw));
            }
            else
                data_raw = JsonConvert.DeserializeObject<List<ReportRegister>>(json);

            return data_raw;
        }
        public static async Task<List<Tags>> TagsRedisData(AppDbContext _context, IRedisService _redis)
        {
            var data_raw = new List<Tags>();
            var json = await _redis.ReadData($"{BusinessConstant.Redis_Root}_{BusinessConstant.Tags_Redis}");
            if (json.IsNullOrEmpty() || json == "[]")
            {
                data_raw = await _context.Tags.ToListAsync();

                // Lưu dữ liệu vào redis
                await _redis.SaveData($"{BusinessConstant.Redis_Root}_{BusinessConstant.Tags_Redis}", JsonConvert.SerializeObject(data_raw));
            }
            else
                data_raw = JsonConvert.DeserializeObject<List<Tags>>(json);

            return data_raw;
        }
        public static async Task<List<ProgramScholarships>> ProgramScholarshipRedisData(AppDbContext _context, IRedisService _redis)
        {
            var data_raw = new List<ProgramScholarships>();
            var json = await _redis.ReadData($"{BusinessConstant.Redis_Root}_{BusinessConstant.ProgramScholarship_Redis}");
            if (json.IsNullOrEmpty() || json == "[]")
            {
                data_raw = await _context.ProgramScholarships.ToListAsync();

                // Lưu dữ liệu vào redis
                await _redis.SaveData($"{BusinessConstant.Redis_Root}_{BusinessConstant.ProgramScholarship_Redis}", JsonConvert.SerializeObject(data_raw));
            }
            else
                data_raw = JsonConvert.DeserializeObject<List<ProgramScholarships>>(json);

            return data_raw;
        }

        public static async Task<List<MenuConfig>> MenuConfigRedisData(AppDbContext _context, IRedisService _redis)
        {
            var data_raw = new List<MenuConfig>();
            var json = await _redis.ReadData($"{BusinessConstant.Redis_Root}_{BusinessConstant.MenuConfig}");
            if (json.IsNullOrEmpty() || json == "[]")
            {
                data_raw = await _context.MenuConfigs.ToListAsync();

                // Lưu dữ liệu vào redis
                await _redis.SaveData($"{BusinessConstant.Redis_Root}_{BusinessConstant.MenuConfig}", JsonConvert.SerializeObject(data_raw));
            }
            else
                data_raw = JsonConvert.DeserializeObject<List<MenuConfig>>(json);

            return data_raw;
        }
        public static async Task<List<RoleConfig>> RoleConfigRedisData(AppDbContext _context, IRedisService _redis)
        {
            var data_raw = new List<RoleConfig>();
            var json = await _redis.ReadData($"{BusinessConstant.Redis_Root}_{BusinessConstant.RoleConfig}");
            if (json.IsNullOrEmpty() || json == "[]")
            {
                data_raw = await _context.RoleConfigs.ToListAsync();

                // Lưu dữ liệu vào redis
                await _redis.SaveData($"{BusinessConstant.Redis_Root}_{BusinessConstant.RoleConfig}", JsonConvert.SerializeObject(data_raw));
            }
            else
                data_raw = JsonConvert.DeserializeObject<List<RoleConfig>>(json);

            return data_raw;
        }

        public static async Task<List<Users>> UserConfigRedisData(AppDbContext _context, IRedisService _redis)
        {
            var data_raw = new List<Users>();
            var json = await _redis.ReadData($"{BusinessConstant.Redis_Root}_{BusinessConstant.UserConfig}");
            if (json.IsNullOrEmpty() || json == "[]")
            {
                data_raw = await _context.Users.ToListAsync();

                // Lưu dữ liệu vào redis
                await _redis.SaveData($"{BusinessConstant.Redis_Root}_{BusinessConstant.UserConfig}", JsonConvert.SerializeObject(data_raw));
            }
            else
                data_raw = JsonConvert.DeserializeObject<List<Users>>(json);

            return data_raw;
        }

        public static async Task<List<RoleMenu>> RoleMenuRedisData(AppDbContext _context, IRedisService _redis)
        {
            var data_raw = new List<RoleMenu>();
            var json = await _redis.ReadData($"{BusinessConstant.Redis_Root}_{BusinessConstant.RoleMenu}");
            if (json.IsNullOrEmpty() || json == "[]")
            {
                data_raw = await _context.RoleMenus.ToListAsync();

                // Lưu dữ liệu vào redis
                await _redis.SaveData($"{BusinessConstant.Redis_Root}_{BusinessConstant.RoleMenu}", JsonConvert.SerializeObject(data_raw));
            }
            else
                data_raw = JsonConvert.DeserializeObject<List<RoleMenu>>(json);

            return data_raw;
        }

        public static async Task<List<Schools>> UniversityRedisData(AppDbContext _context, IRedisService _redis)
        {
            var data_raw = new List<Schools>();
            var json = await _redis.ReadData($"{BusinessConstant.Redis_Root}_{BusinessConstant.Universities}");
            if (json.IsNullOrEmpty() || json == "[]")
            {
                data_raw = await _context.Schools.ToListAsync();

                // Lưu dữ liệu vào redis
                await _redis.SaveData($"{BusinessConstant.Redis_Root}_{BusinessConstant.Universities}", JsonConvert.SerializeObject(data_raw));
            }
            else
                data_raw = JsonConvert.DeserializeObject<List<Schools>>(json);

            return data_raw;
        }

        public static async Task<List<Majors>> MajorRedisData(AppDbContext _context, IRedisService _redis)
        {
            var data_raw = new List<Majors>();
            var json = await _redis.ReadData($"{BusinessConstant.Redis_Root}_{BusinessConstant.Major_Redis}");
            if (json.IsNullOrEmpty() || json == "[]")
            {
                data_raw = await _context.Majors.ToListAsync();

                // Lưu dữ liệu vào redis
                await _redis.SaveData($"{BusinessConstant.Redis_Root}_{BusinessConstant.Major_Redis}", JsonConvert.SerializeObject(data_raw));
            }
            else
                data_raw = JsonConvert.DeserializeObject<List<Majors>>(json);

            return data_raw;
        }
    }
}

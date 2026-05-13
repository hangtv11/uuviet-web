using DuringTest;
using DuringTest.Common.Extension;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pipelines.Sockets.Unofficial.Arenas;
using UuViet.Dtos;
using UuViet.Models;

namespace UuViet.Controllers
{
    public class SchoolController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IBreadcrumbService _breadcrumb;

        public SchoolController(AppDbContext context, IBreadcrumbService breadcrumb)
        {
            _context = context;
            _breadcrumb = breadcrumb;
        }

        public IActionResult Index()
        {
            _breadcrumb.SetRoot();
            _breadcrumb.SetController("School", "Trường học");
            return View();
        }
        public IActionResult GoToDetail(string slug)
        {
            var breadcrumbData = new List<BreadcrumbModel>
            {
                new BreadcrumbModel("Trang chủ", "/"),
                new BreadcrumbModel("Trường học", "/Scholarship")
            };

            TempData["Breadcrumb"] = System.Text.Json.JsonSerializer.Serialize(breadcrumbData);

            return RedirectToAction("Details", "CommonShow", new { request = slug });
        }
        public async Task<IActionResult> Details([FromQuery] Guid request)
        {
            try
            {
                var data = await _context.News.FindAsync(request);
                var result = new ResultDetailDto()
                {
                    content = data.Content,
                    id = data.NewsId,
                    image = data.FeaturedImage,
                    title = data.Title,
                    created = data.CreatedAt.DateTimeNullToFullTimeString()
                };
                return View(result);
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
        public async Task<IActionResult> GetAllSchools()
        {
            try
            {
                var schools = await _context.Schools
                .Where(s => s.Status == true)
                .Select(s => new
                {
                    id = s.SchoolId,
                    name = s.SchoolName,
                    nameEn = s.SchoolNameEn,
                    area = s.Area,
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
        public async Task<IActionResult> GetData([FromQuery] string area, string city, Guid? universityId, int index = 1, int page_size = 9)
        {
            try
            {
                var query = _context.Schools
                    .Where(s => s.Status == true && (String.IsNullOrEmpty(area) || s.Area == area) && (String.IsNullOrEmpty(city) || s.City == city) && (!universityId.HasValue || s.SchoolId == universityId));

                var total = await query.CountAsync();

                var schools = await query
                    .Select(s => new
                    {
                        id = s.SchoolId,
                        name = s.SchoolName,
                        nameEn = s.SchoolNameEn,
                        area = s.Area,
                        city = s.City,
                        educationLevel = s.EducationLevel,
                        logo = s.Logo,
                        deadline = s.ApplicationDeadline.ToString("dd/MM/yyyy"),
                        from = "school"
                    })
                    .Skip((index - 1) * page_size)
                    .Take(page_size)
                    .ToListAsync();

                return Json(new { index, page_size, total, thong_tin = schools });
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

        [HttpPost]
        public async Task<IActionResult> GetPostsOfSchool([FromBody] RequestSchoolPosts request)
        {
            try
            {
                if (request == null) request = new RequestSchoolPosts();

                var query = from news in _context.News
                           from school in _context.Schools
                           where school.Status == true 
                           && school.TagId != null 
                           && news.Tags != null
                           && news.Tags.Contains(school.TagId)
                           && (!request.id.HasValue || school.SchoolId == request.id)
                           select new ResultDetailSchoolPosts
                           {
                               address = news.Address ?? "",
                               program = news.Program ?? "",
                               support = news.Support ?? "",
                               path = news.FeaturedImage ?? "",
                               end_date = news.EndDate.DateTimeNullToString(),
                               title = news.Title ?? "",
                               id = news.NewsId,
                               schoolid = school.SchoolId,
                               area = school.Area,
                               educationlevel = school.EducationLevel,
                               deadline = school.ApplicationDeadline.ToString("dd/MM/yyyy"),
                               slug = news.Slug,
                               @from = "school",
                           };

                var total = await query.CountAsync();
                var infor_get = await query
                    .Skip((request.index - 1) * request.page_size)
                    .Take(request.page_size)
                    .ToListAsync();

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
    }
}

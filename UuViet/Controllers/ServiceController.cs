using DuringTest;
using Microsoft.AspNetCore.Mvc;

namespace UuViet.Controllers
{
    public class ServiceController : Controller
    {
        private readonly AppDbContext _context;

        public ServiceController(AppDbContext context)
        {
            _context = context;
        }

        public ActionResult Index() => View();
    }
}

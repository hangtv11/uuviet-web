using Microsoft.AspNetCore.Mvc;

namespace UuViet.Controllers
{
    public class HandBookController : Controller
    {
        public IActionResult Index() => View();
        public IActionResult Details() => View();
    }
}

using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

using UuViet.Models;

namespace UuViet
{
    public interface IBreadcrumbService
    {
        void SetRoot(string title = "Trang chủ", string url = "/");
        void SetController(string controller, string title = null);
        void Add(string title, string url = "", bool isActive = false);
        List<BreadcrumbModel> Get();
        void Clear();
    }
    public class BreadcrumbService : IBreadcrumbService
    {
        private readonly List<BreadcrumbModel> _items = new();
        private readonly ITempDataDictionary _tempData;

        public BreadcrumbService(
          IHttpContextAccessor httpContextAccessor,
          ITempDataDictionaryFactory factory)
        {
            _tempData = factory.GetTempData(httpContextAccessor.HttpContext);

            // 🔥 load từ TempData
            if (_tempData.ContainsKey("Breadcrumb"))
            {
                var json = _tempData["Breadcrumb"]?.ToString();

                if (!string.IsNullOrEmpty(json))
                {
                    var data = System.Text.Json.JsonSerializer.Deserialize<List<BreadcrumbModel>>(json);
                    if (data != null)
                    {
                        _items.AddRange(data);
                    }
                }
            }
        }

        public void SetRoot(string title = "Trang chủ", string url = "/")
        {
            _items.Clear();
            _items.Add(new BreadcrumbModel(title, url, false));
        }

        public void SetController(string controller, string title = null)
        {
            if (_items.Count == 0)
            {
                SetRoot();
            }

            if (!string.IsNullOrEmpty(controller) && controller != "Home")
            {
                _items.Add(new BreadcrumbModel(
                    title ?? GetControllerDisplayName(controller),
                    $"/{controller}",
                    false
                ));
            }
        }

        public void Add(string title, string url = "", bool isActive = false)
        {
            _items.Add(new BreadcrumbModel(title, url, isActive));
        }

        public List<BreadcrumbModel> Get()
        {
            if (_items.Count > 0)
            {
                // đảm bảo item cuối là active
                for (int i = 0; i < _items.Count; i++)
                    _items[i].IsActive = false;

                _items[^1].IsActive = true;
            }

            return _items;
        }

        public void Clear()
        {
            _items.Clear();
        }

        private string GetControllerDisplayName(string controller)
        {
            return controller switch
            {
                "News" => "Tin tức",
                "Scholarship" => "Học bổng",
                "CommonShow" => "Thông tin chung",
                "HandBook" => "Cẩm nang",
                "Service" => "Dịch vụ",
                "Introduce" => "Giới thiệu",
                _ => controller
            };
        }
    }

    public class BreadcrumbFilter : IActionFilter
    {
        private readonly IBreadcrumbService _breadcrumb;

        public BreadcrumbFilter(IBreadcrumbService breadcrumb)
        {
            _breadcrumb = breadcrumb;
        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
            var breadcrumb = context.HttpContext.RequestServices.GetService<IBreadcrumbService>();

            // ❗ nếu đã có breadcrumb từ TempData → bỏ qua
            if (breadcrumb.Get().Count > 0)
                return;

            var controller = context.RouteData.Values["controller"]?.ToString();

            breadcrumb.SetRoot();
            breadcrumb.SetController(controller);
        }

        public void OnActionExecuted(ActionExecutedContext context) { }
    }
}

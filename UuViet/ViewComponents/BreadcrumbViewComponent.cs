using Microsoft.AspNetCore.Mvc;
using UuViet.Models;

namespace UuViet.ViewComponents
{
    public class BreadcrumbViewComponent : ViewComponent
    {
        //public async Task<IViewComponentResult> InvokeAsync()
        //{
        //    var routeData = ViewContext.RouteData;
        //    var controller = routeData.Values["controller"]?.ToString();
        //    var action = routeData.Values["action"]?.ToString();

        //    // Hide breadcrumbs on Home/Index
        //    if (controller == "Home" && (action == null || action == "Index"))
        //    {
        //        return Content(""); // Return empty content
        //    }

        //    var breadcrumbs = GetBreadcrumbs(routeData);
        //    return View(breadcrumbs);
        //}

        //private List<BreadcrumbModel> GetBreadcrumbs(Microsoft.AspNetCore.Routing.RouteData routeData)
        //{
        //    var breadcrumbs = new List<BreadcrumbModel>();
        //    var controller = routeData.Values["controller"]?.ToString();
        //    var action = routeData.Values["action"]?.ToString();

        //    // Always add home
        //    breadcrumbs.Add(new BreadcrumbModel("Trang chủ", "/", controller == "Home" && action == "Index"));

        //    // Add controller level breadcrumb
        //    if (!string.IsNullOrEmpty(controller) && controller != "Home")
        //    {
        //        var controllerText = GetControllerDisplayName(controller);
        //        breadcrumbs.Add(new BreadcrumbModel(controllerText, $"/{controller}", action == "Index"));
        //    }

        //    // Add action level breadcrumb if not Index
        //    if (!string.IsNullOrEmpty(action) && action != "Index")
        //    {
        //        var actionText = GetActionDisplayName(action);
        //        breadcrumbs.Add(new BreadcrumbModel(actionText, $"/{controller}/{action}", true));
        //    }

        //    return breadcrumbs;
        //}

        private readonly IBreadcrumbService _breadcrumb;

        public BreadcrumbViewComponent(IBreadcrumbService breadcrumb)
        {
            _breadcrumb = breadcrumb;
        }

        public IViewComponentResult Invoke()
        {
            var items = _breadcrumb.Get();

            if (items == null || items.Count <= 1)
            {
                return Content("");
            }

            return View(items);
        }

        private string GetControllerDisplayName(string controller)
        {
            return controller switch
            {
                "Scholarship" => "Học bổng",
                "School" => "Trường học",
                "HandBook" => "Cẩm nang",
                "Service" => "Dịch vụ",
                "Introduce" => "Giới thiệu",
                _ => controller
            };
        }

        private string GetActionDisplayName(string action)
        {
            return action switch
            {
                "Details" => "Chi tiết",
                _ => action
            };
        }
    }
}
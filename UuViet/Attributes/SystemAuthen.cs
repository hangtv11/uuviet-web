using Microsoft.AspNetCore.Mvc.Filters;

namespace DuringTest.Attributes
{
    public class SystemAuthen : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            //Lấy thông tin cài đặt
 
            base.OnActionExecuting(context);
        }

    }
}

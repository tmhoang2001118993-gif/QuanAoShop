using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace QuanAoShop.Filters
{
    /// <summary>Yêu cầu đã đăng nhập (dựa trên Session).</summary>
    public class LoginRequiredAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var http = context.HttpContext;
            if (http.Session.GetInt32("UserId") == null)
            {
                string? ret = http.Request.Method == "GET"
                    ? http.Request.Path.Value + http.Request.QueryString.Value
                    : null;
                context.Result = new RedirectToActionResult("Login", "Account", new { area = "KhachHang", returnUrl = ret });
            }
        }
    }

    /// <summary>Chỉ cho tài khoản có vai trò Admin.</summary>
    public class AdminOnlyAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var http = context.HttpContext;
            if (http.Session.GetInt32("UserId") == null)
            {
                string? ret = http.Request.Method == "GET"
                    ? http.Request.Path.Value + http.Request.QueryString.Value
                    : null;
                context.Result = new RedirectToActionResult("Login", "Account", new { area = "KhachHang", returnUrl = ret });
            }
            else if (http.Session.GetString("Role") != "Admin")
            {
                context.Result = new StatusCodeResult(403);
            }
        }
    }
}

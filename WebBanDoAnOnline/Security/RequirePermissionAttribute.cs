using System.Web.Mvc;
using System.Web.Routing;
using WebBanDoAnOnline.Models;

namespace WebBanDoAnOnline.Security
{
    public class RequirePermissionAttribute : FilterAttribute, IAuthorizationFilter
    {
        private readonly string _permission;

        public RequirePermissionAttribute(string permission)
        {
            _permission = permission;
        }

        public void OnAuthorization(AuthorizationContext filterContext)
        {
            var session = filterContext.HttpContext.Session;
            var user = session?["TaiKhoan"] as TaiKhoan;

            // 1. Chưa đăng nhập -> chuyển về trang đăng nhập
            if (user == null)
            {
                if (filterContext.HttpContext.Request.IsAjaxRequest())
                {
                    filterContext.HttpContext.Response.StatusCode = 401;
                    filterContext.Result = new JsonResult
                    {
                        Data = new { success = false, message = "Phiên đăng nhập đã hết hạn." },
                        JsonRequestBehavior = JsonRequestBehavior.AllowGet
                    };
                    return;
                }

                filterContext.Result = new RedirectToRouteResult(
                    new RouteValueDictionary(new
                    {
                        controller = "TaiKhoan",
                        action = "DangNhap",
                        returnUrl = filterContext.HttpContext.Request.RawUrl
                    }));
                return;
            }

            // 2. Đã đăng nhập nhưng không có quyền
            if (!PermissionHelper.Has(_permission))
            {
                if (filterContext.HttpContext.Request.IsAjaxRequest())
                {
                    filterContext.HttpContext.Response.StatusCode = 403;
                    filterContext.Result = new JsonResult
                    {
                        Data = new { success = false, message = "Bạn không có quyền thực hiện thao tác này." },
                        JsonRequestBehavior = JsonRequestBehavior.AllowGet
                    };
                    return;
                }

                filterContext.Result = new HttpStatusCodeResult(403);
            }
        }
    }
}
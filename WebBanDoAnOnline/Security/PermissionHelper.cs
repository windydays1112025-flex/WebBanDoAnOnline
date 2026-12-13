using System.Collections.Generic;
using System.Web;
using WebBanDoAnOnline.Models;

namespace WebBanDoAnOnline.Security
{
    public static class PermissionHelper
    {
        public static HashSet<string> GetCurrentPermissions()
        {
            var session = HttpContext.Current?.Session;
            if (session == null) return new HashSet<string>();

            var perms = session["Permissions"] as HashSet<string>;
            if (perms != null) return perms;

            // Fallback: nếu đã có Session["TaiKhoan"] nhưng chưa có Session["Permissions"]
            var user = session["TaiKhoan"] as TaiKhoan;
            if (user != null)
            {
                perms = RolePermissionConfig.GetPermissions(user);
                session["Permissions"] = perms;
                return perms;
            }

            return new HashSet<string>();
        }

        public static bool Has(string permission)
        {
            if (string.IsNullOrEmpty(permission)) return false;
            return GetCurrentPermissions().Contains(permission);
        }
    }
}
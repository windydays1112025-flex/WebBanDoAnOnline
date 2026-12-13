using System.Collections.Generic;
using WebBanDoAnOnline.Models;

namespace WebBanDoAnOnline.Security
{
    public static class Permissions
    {
        public const string AdminAccess = "Admin.Access";

        public const string OrderView = "Order.View";
        public const string OrderUpdateStatus = "Order.UpdateStatus";

        public const string ProductManage = "Product.Manage";
        public const string CategoryManage = "Category.Manage";
        public const string ReviewManage = "Review.Manage";

        public const string AccountView = "Account.View";
        public const string AccountBan = "Account.Ban";
        public const string AccountDelete = "Account.Delete";
        public const string AccountCreateEmployee = "Account.CreateEmployee";
        public const string AccountCreateManager = "Account.CreateManager";
    }

    public static class RolePermissionConfig
    {
        private static readonly Dictionary<string, HashSet<string>> _roleMap =
            new Dictionary<string, HashSet<string>>
            {
                ["Nhân viên"] = new HashSet<string>
            {
                Permissions.AdminAccess,
                Permissions.OrderView,
                Permissions.OrderUpdateStatus,
                Permissions.ReviewManage,
                Permissions.AccountView,
                Permissions.AccountBan
            },
                ["Quản lý"] = new HashSet<string>
            {
                Permissions.AdminAccess,
                Permissions.OrderView,
                Permissions.OrderUpdateStatus,
                Permissions.ProductManage,
                Permissions.CategoryManage,
                Permissions.ReviewManage,
                Permissions.AccountView,
                Permissions.AccountBan,
                Permissions.AccountDelete,
                Permissions.AccountCreateEmployee
            }
            };

        public static HashSet<string> GetPermissions(TaiKhoan user)
        {
            if (user == null || string.IsNullOrEmpty(user.VaiTro))
                return new HashSet<string>();

            var result = _roleMap.TryGetValue(user.VaiTro, out var perms)
                ? new HashSet<string>(perms)
                : new HashSet<string>();

            // Giữ rule đặc biệt cho tài khoản "admin" như hiện tại
            if (user.TenTK == "admin")
            {
                result.Add(Permissions.AccountCreateManager);
            }

            return result;
        }
    }
}
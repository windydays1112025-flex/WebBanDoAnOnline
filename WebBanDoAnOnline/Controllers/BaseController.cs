using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebBanDoAnOnline.Models;

namespace WebBanDoAnOnline.Controllers
{
    public class BaseController : Controller
    {
        protected DataClasses1DataContext db;

        public BaseController()
        {
            var conn = System.Configuration.ConfigurationManager
                .ConnectionStrings["BanDoAnOnlineConnectionString"];
            if (conn != null)
            {
                db = new DataClasses1DataContext(conn.ConnectionString);
            }
        }

        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if (db != null)
            {
                ViewBag.DanhMucList = db.DanhMucs
                    .Where(x => x.isDelete != 1)
                    .ToList();
            }

            base.OnActionExecuting(filterContext);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && db != null)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}

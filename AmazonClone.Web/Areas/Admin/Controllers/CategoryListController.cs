using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace AmazonClone.Web.Areas.Admin.Controllers
{
    public class CategoryListController : Controller
    {
        // GET: Admin/CategoryList
        public ActionResult Index()
        {
            return View();
        }
    }
}
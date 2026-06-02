using System.Web.Mvc;

namespace AmazonClone.Web.Areas.Admin.Controllers
{
    public class HomeController : Controller
    {
        // GET: Admin/Home
        public ActionResult Index()
        {
            ViewBag.TotalCategories = 0;
            ViewBag.TotalProducts = 0;
            ViewBag.TotalOrders = 0;
            ViewBag.TotalCustomers = 0;

            return View();
        }
    }
}
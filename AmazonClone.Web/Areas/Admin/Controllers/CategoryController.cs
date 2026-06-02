using System;
using System.Web.Mvc;
using AmazonClone.Abstract.Services;
using AmazonClone.BLL;
using AmazonClone.Models;

namespace AmazonClone.Web.Areas.Admin.Controllers
{
    public class CategoryController : Controller
    {
        private readonly ICategoryService _categoryService;

        public CategoryController()
        {
            _categoryService = new CategoryService();
        }

        public ActionResult Create()
        {
            Category category = new Category
            {
                IsActive = true
            };

            return View(category);
        }

        [HttpPost]
        public ActionResult Create(Category category)
        {
            try
            {
                _categoryService.Save(category);

                TempData["SuccessMessage"] = "Category saved successfully.";

                return RedirectToAction("Create");
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = ex.Message;
                return View(category);
            }
        }
    }
}
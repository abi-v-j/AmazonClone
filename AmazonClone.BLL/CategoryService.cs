using System;
using AmazonClone.Abstract.Repositories;
using AmazonClone.Abstract.Services;
using AmazonClone.DAL;
using AmazonClone.Models;

namespace AmazonClone.BLL
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;

        public CategoryService()
        {
            _categoryRepository = new CategoryRepository();
        }

        public void Save(Category category)
        {
            if (category == null)
            {
                throw new Exception("Category data is required.");
            }

            if (string.IsNullOrWhiteSpace(category.CategoryName))
            {
                throw new Exception("Category name is required.");
            }

            category.CategoryName = category.CategoryName.Trim();

            _categoryRepository.Insert(category);
        }
    }
}
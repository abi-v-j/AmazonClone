using AmazonClone.Models;

namespace AmazonClone.Abstract.Repositories
{
    public interface ICategoryRepository
    {
        void Insert(Category category);
    }
}
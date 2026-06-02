using System.Data;
using System.Data.SqlClient;
using AmazonClone.Abstract.Repositories;
using AmazonClone.Models;

namespace AmazonClone.DAL
{
    public class CategoryRepository : ICategoryRepository
    {
        public void Insert(Category category)
        {
            using (SqlConnection connection = DbConnectionFactory.CreateConnection())
            {
                using (SqlCommand command = new SqlCommand("dbo.usp_PIM_Category_Insert", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@CategoryName", category.CategoryName);
                    command.Parameters.AddWithValue("@IsActive", category.IsActive);

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}
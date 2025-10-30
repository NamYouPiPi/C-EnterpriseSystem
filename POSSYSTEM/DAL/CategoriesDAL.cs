using POSSYSTEM.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace POSSYSTEM.DataAccess
{
    public class CategoriesDAL
    {
        private Connection dbhelper = new Connection();

        // getlist category
        public DataTable GetAllCategories()
        {
            return dbhelper.ExecuteStoredProcedure("dbo.Sp_GetAllCategories");
        }


        // insert category
      
        public int InsertCategory(Categories category)
        {
            SqlParameter[] parameters = new SqlParameter[] {
                new SqlParameter("@c_name" , category.CategoryName)
            };

            var result = dbhelper.ExecuteNonQueryStoredProcedure("dbo.sp_insert_category", parameters);
            return result;

        }
        
        
        public int UpdateCategory(Categories categories)
        {
            SqlParameter[] parameters = new SqlParameter[] {
                new SqlParameter("@Id", categories.CategoryId),
                new SqlParameter("@Name", categories.CategoryName)
            };
            var updateCategory = dbhelper.ExecuteNonQueryStoredProcedure("dbo.sp_update_category", parameters);
            return updateCategory;
        }
        public int DeleteCategory(int categoryId)
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
        new SqlParameter("@Id", categoryId)
            };

            var result = dbhelper.ExecuteNonQueryStoredProcedure("dbo.sp_delete_category", parameters);
            return result; 
        }
        //public List<Categories> GetProductsByCategory()
        //{
        //    List<Categories> categoriesList = new List<Categories>();
        //    string query = "SELECT * FROM Categories";
        //    using (SqlConnection con = dbhelper.GetConnection())
        //    {
        //        using (SqlCommand cmd = new SqlCommand(query, con))
        //        {
        //            con.Open();
        //            using (SqlDataReader reader = cmd.ExecuteReader())
        //            {
        //                while (reader.Read())
        //                {
        //                    Categories category = new Categories
        //                    {
        //                        CategoryId = Convert.ToInt32(reader["C_Id"]),
        //                        CategoryName = reader["C_Name"].ToString()
        //                    };
        //                    categoriesList.Add(category);
        //                }
        //                return categoriesList;
        //            }
        //        }
        //    }
        //}
    }
}



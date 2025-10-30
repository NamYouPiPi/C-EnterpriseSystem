using POSSYSTEM.Data;
using POSSYSTEM.DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POSSYSTEM.BLL
{
    public class CategoriesBLL
    {
        private readonly CategoriesDAL categoriesDal = new CategoriesDAL();
        //private readonly 
        public DataTable GetAllCategories()
        {
            var dt = categoriesDal.GetAllCategories();
                return dt;
        }

        public void AddCategory (Categories c)
        {
            if (string.IsNullOrEmpty(c.CategoryName))
                throw new ArgumentException("Category Name can't  empty ");
            
            categoriesDal.InsertCategory(c);

        }

    }
}

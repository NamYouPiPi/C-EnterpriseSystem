 using POSSYSTEM.Data;
using System;
using System.Data;
using System.Data.SqlClient;

namespace POSSYSTEM.DataAccess
{
    public class ProductDAL
    {

        private Connection dbhelper = new Connection();


        public DataTable GetAllCardForSale()
        {
            return dbhelper.ExecuteStoredProcedure("dbo.sp_product_card");
        }


        public DataTable GetAllProducts()
        {
            return dbhelper.ExecuteStoredProcedure("dbo.sp_Getlist_product");
        }
        public int IncrementProductStock(int productId, int quantity)
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
        new SqlParameter("@ProductId", SqlDbType.Int) { Value = productId },
        new SqlParameter("@Quantity", SqlDbType.Int) { Value = quantity }
            };

            return dbhelper.ExecuteNonQueryStoredProcedure("Sp_IncrementProductStock", parameters);
        }
          public DataTable Reorderlevelproduct() 
        {
           return dbhelper.ExecuteStoredProcedure("dbo.sp_ReorderLevel_Product");
        }
        public int AddProduct(Products p)
        {
            //var conn = new Connection();
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@C_Id", p.CategoryId) ,
                new SqlParameter("@Name", p.ProductName),
                new SqlParameter("@Image", SqlDbType.VarBinary) { Value = p.ImageProduct ?? (object)DBNull.Value },
                new SqlParameter("@unit", p.ProductUnit),
                new SqlParameter("@costPrice", p.CostPrice),
                new SqlParameter("@salePrice", p.SalePrice),
                new SqlParameter("@IsActive", p.Status)
            };

            return  dbhelper.ExecuteNonQueryStoredProcedure("Sp_AddProducts", parameters);
        }
        public int UpdatedProduct(Products products)
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Pro_Id" , products.ProductId),
                new SqlParameter("@C_Id" , products.CategoryId),
                new SqlParameter("@Name" , products.ProductName),
                  new SqlParameter("@Image", SqlDbType.VarBinary) { Value = products.ImageProduct ?? (object)DBNull.Value },
                new SqlParameter("@unit" , products.ProductUnit),
                new SqlParameter("@costPrice" , products.CostPrice),
                new SqlParameter("@salePrice" , products.SalePrice),
                new SqlParameter("@IsActive" , products.Status)
            };
            var updateProduct = dbhelper.ExecuteNonQueryStoredProcedure("Sp_UpdateProducts", parameters);
            return updateProduct;
        }
        public int  DeletedProduct(int Pid)
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Pro_Id" , Pid),
            };
           var result  = dbhelper.ExecuteNonQueryStoredProcedure("dbo.Sp_DeleteProduct" , parameters);
           return result;
        }
       
        // search product by name 
        public DataTable SearchProductByName(string Name)
        {
            using (var con = dbhelper.GetConnection())
            {
                if(con.State == ConnectionState.Open) con.Open();
                var cmd = new SqlCommand("dbo.Sp_SeacrchProductByName", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Name", Name);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // filter by category 

        public DataTable FilterByCategory(int CId)
        {
            using (var con = dbhelper.GetConnection())
            {
                if (con.State == ConnectionState.Open)
                    con.Open();
                var cmd = new SqlCommand("sp_FilterByCategories", con); 
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CId", CId);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }


        public DataTable SearrchProductCard(string text)
        {
            var con = dbhelper.GetConnection();
            using (SqlCommand cmd = new SqlCommand("dbo.SearchProductsByNameCard", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@SearchText", text);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }




    } 
  
}
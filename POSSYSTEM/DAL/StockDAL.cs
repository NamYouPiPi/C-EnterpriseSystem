using Microsoft.Reporting.WinForms;
using POSSYSTEM.Data;
using POSSYSTEM.DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace POSSYSTEM.DAL
{
    public class StockDAL
    {
        Connection dbhelper = new Connection(); 

        public DataTable GetAllStock()
        {
            return dbhelper.ExecuteStoredProcedure("sp_GetAll_Stock");
        }

    public DataTable GetProductLowStock()
        {
            var con = dbhelper.GetConnection();
            SqlCommand cmd = new SqlCommand("select * from fn_GetLowStockProducts();", con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public void UpdateProductStock(int productId, int quantity)
        {
            var con = dbhelper.GetConnection();
            using (var cmd = new SqlCommand("UpdateProductStock", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ProductId", productId);
                cmd.Parameters.AddWithValue("@Quantity", quantity);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public int AddStock(Stock s)
        {
            SqlParameter[] parameters = new SqlParameter[]
               {
                new SqlParameter("@spp_id", s.SupplierId),
                new SqlParameter("@pro_id", s.ProductId),
                new SqlParameter("@qty", s.Quantity ),
                new SqlParameter("@reorder", s.ReorderLavel),
                new SqlParameter("@update", s.LastUpdae)
            };
            var result = dbhelper.ExecuteNonQueryStoredProcedure("sp_insert_stock", parameters);   
            return result;
        }

        public int updateStock(Stock s)
        {
            SqlParameter[] parameters = new SqlParameter[]
               {
                new SqlParameter("@s_id", s.StockId),
                new SqlParameter("@spp_id", s.SupplierId),
                new SqlParameter("@pro_id", s.ProductId),
                new SqlParameter("@qty", s.Quantity ),
                new SqlParameter("@reorder", s.ReorderLavel),
                new SqlParameter("@update", s.LastUpdae)
            };
            var result = dbhelper.ExecuteNonQueryStoredProcedure("sp_update_stock", parameters);
            return result;
        }

        public int deleteStock(int StockId)
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@stockId", StockId)
            };
            var result = dbhelper.ExecuteNonQueryStoredProcedure("sp_delete_stock", parameters);
            return result;
        }
   
        public DataTable GetStockReorderLevel()
        {
            return dbhelper.ExecuteStoredProcedure("dbo.sp_ReorderLevel_stock");
        }



        //reporting
        public ReportDataSource GetReportStock()
        {
            try
            {
                var con = dbhelper.GetConnection();
                SqlCommand cmd = new SqlCommand("SP_REPORTSTOCK", con);
                cmd.CommandType = CommandType.StoredProcedure;
                DataTable dt  = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                return new ReportDataSource("ReportStock", dt);

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error generating report: {ex.Message}", "Error",
                   MessageBoxButtons.OK, MessageBoxIcon.Error);
                throw;

            }
        }

    }
}

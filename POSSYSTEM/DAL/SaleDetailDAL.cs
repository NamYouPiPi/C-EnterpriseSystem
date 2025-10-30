using Microsoft.Reporting.WinForms;
using POSSYSTEM.DataAccess;
using POSSYSTEM.Models;
using POSSYSTEM.Report;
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
    public class SaleDetailDAL
    {
        private readonly Connection dbhelper = new Connection();
        public void AddSaleDetail(SaleDetail sd)
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@SaleId" , sd.SaleId) ,
                new SqlParameter("@ProductId" , sd.ProductId) ,
                new SqlParameter("@Quantity" , sd.Quantity) ,
                new SqlParameter("@UnitPrice" , sd.Price),
                new SqlParameter("Discount" , sd.Discount) ,
                new SqlParameter("@Total" , sd.TotalAmount) ,
            };
            var result = dbhelper.ExecuteNonQueryStoredProcedure("Sp_Add_SaleDetail", parameters);
        }
        public ReportDataSource getReport(int id)
        {
            try
            {
                using (var con = dbhelper.GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand("sp_GetInvoice_Sales", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@SaleId", id);
                        DataTable dt = new DataTable("SaleInvoice");
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                        return new ReportDataSource("SaleReport", dt); 
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error generating report: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                throw;
            }
        }
        public ReportDataSource ReportForSaleToday()
        {
            try
            {
                var con = dbhelper.GetConnection();
                if (con.State == ConnectionState.Closed) con.Open();
                SqlCommand cmd = new SqlCommand("dbo.sp_sale_ReportforToday", con);
                cmd.CommandType = CommandType.StoredProcedure;
                DataTable dt = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
               
                return new ReportDataSource("SaleReportRangDay", dt);


            }catch(Exception ex)
            {
                MessageBox.Show($"Error generating report: {ex.Message}", "Error",
                   MessageBoxButtons.OK, MessageBoxIcon.Error);
                throw;
            }
        }
        public ReportDataSource ReportforSaleBetweenDate(DateTime StartDate, DateTime EndDate)
        {
            try
            {
                using (var con = dbhelper.GetConnection())
                {
                    if (con.State == ConnectionState.Closed) con.Open();
                    
                    using (SqlCommand cmd = new SqlCommand("sp_reportSalebetWeenDate", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@StartDate", StartDate.Date);
                        cmd.Parameters.AddWithValue("@EndDate", EndDate.Date);
                        DataTable dt = new DataTable();
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                        
                        return new ReportDataSource("SaleReportRangDay", dt);
                    }
                }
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

using POSSYSTEM.DataAccess;
using System;
using System.Data;
using System.Data.SqlClient;

namespace POSSYSTEM.DAL
{
    public class HomeDAL
    {
        private readonly Connection dbhelper = new Connection();

        // Get sales data for last 7 days (for chart)
        public DataTable GetSalesChartData(int days = 7)
        {
            const string sql = @"
                SELECT 
                    CAST(SaleDate AS DATE) as SaleDate,
                    COUNT(*) as OrderCount,
                    ISNULL(SUM(TotalAmount), 0) as TotalSales
                FROM Sales
                WHERE SaleDate >= DATEADD(DAY, -@Days, GETDATE())
                GROUP BY CAST(SaleDate AS DATE)
                ORDER BY CAST(SaleDate AS DATE)";

            using (var con = dbhelper.GetConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@Days", days);
                using (var da = new SqlDataAdapter(cmd))
                {
                    var dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        // Get payment data for last 7 days (for chart)
    

        // Get today's statistics
        public DataTable GetTodayStats()
        {
            return dbhelper.ExecuteStoredProcedure("dbo.Sp_GetDashboardSummary");
        }
        public decimal GetTodaySalesTotal()
        {
            var result = dbhelper.ExecuteScalarStoredProcedure("Sp_GetTodaySalesTotal");
            return result == DBNull.Value ? 0m : Convert.ToDecimal(result);
        }


        public decimal GetYesterdaySalesTotal()
        {
            var result = dbhelper.ExecuteScalarStoredProcedure("Sp_GetYesterdaySalesTotal");
            return result == DBNull.Value ? 0m : Convert.ToDecimal(result);
        }

        // Get today's order count
        public int GetTodayOrderCount()
        {
            var result = dbhelper.ExecuteScalarStoredProcedure("Sp_GetTodayOrderCount");
            return Convert.ToInt32(result);
        }

        // Get yesterday's order count
        public int GetYesterdayOrderCount()
        {
            var result = dbhelper.ExecuteScalarStoredProcedure("Sp_GetYesterdayOrderCount");
            return Convert.ToInt32(result);
        }

        public decimal GetTodayPaymentsTotal()
        {
            var result = dbhelper.ExecuteScalarStoredProcedure("Sp_GetTodayPaymentsTotal");
            return result == DBNull.Value ? 0m : Convert.ToDecimal(result);
        }

        // Get yesterday's payments total
        public decimal GetYesterdayPaymentsTotal()
        {
            var result = dbhelper.ExecuteScalarStoredProcedure("Sp_GetYesterdayPaymentsTotal");
            return result == DBNull.Value ? 0m : Convert.ToDecimal(result);
        }

        // Get today's payment count
        public int GetTodayPaymentCount()
        {
            var result = dbhelper.ExecuteScalarStoredProcedure("Sp_GetTodayPaymentCount");
            return Convert.ToInt32(result);
        }

        public int GetCountYesterDay()
        {
            var result = dbhelper.ExecuteScalarStoredProcedure("Sp_GetCountYesterDay");
            return Convert.ToInt32(result);
        }






    }
}

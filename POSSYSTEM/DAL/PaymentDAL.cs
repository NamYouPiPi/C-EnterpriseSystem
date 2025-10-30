using Microsoft.Reporting.WinForms;
using POSSYSTEM.Data;
using POSSYSTEM.DataAccess;
using System;
using System.Data;
using System.Data.SqlClient;

namespace POSSYSTEM.DataAccess
{
    public class PaymentDAL
    {
       Connection dbhelper = new Connection();  

        public DataTable GetAllPayment()
        {
            return dbhelper.ExecuteStoredProcedure("sp_GetListPayment");
        }
        
        public int InsertPayment(Payments p)
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                    new SqlParameter("@SaleId", p.SaleId),
                    new SqlParameter("@PaymentDate", (object)p.PaymentDate ?? DBNull.Value),
                    new SqlParameter("@PaymentMethod", (object)(p.PaymentMethod ?? string.Empty)),
                    new SqlParameter("@Amount", p.Amount),
                    new SqlParameter("@Currency", (object)(p.Currency ?? "USD")),
                    new SqlParameter("@Status", (object)(p.Status ?? "Pending")),
                    new SqlParameter("@pay", p.AmountPaid),
                    new SqlParameter("@returnPay", p.ReturnAmountPaid),
                    new SqlParameter("@Notes", (object)(p.Notes) ?? DBNull.Value),
            };

            var scalar = dbhelper.ExecuteScalarStoredProcedure("dbo.sp_InsertPayment", parameters);
            if (scalar == null || scalar == DBNull.Value) return 0;
            return Convert.ToInt32(scalar);
        }

        public ReportDataSource paymentReport()
        {
            var con = dbhelper.GetConnection();
            if (con.State == ConnectionState.Closed) con.Open();
            SqlCommand cmd = new SqlCommand("sp_ReportPayment", con);
            cmd.CommandType = CommandType.StoredProcedure;
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            return new ReportDataSource("Payment", dt);


        }
    
       public ReportDataSource PaymentToday()
        {
            var con = dbhelper.GetConnection(); 
         if (con.State == ConnectionState.Closed) con.Open();
            SqlCommand cmd = new SqlCommand("sp_paymentToday", con);
            cmd.CommandType = CommandType.StoredProcedure;
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            return new ReportDataSource("PaymentToday", dt);
        }
       
    }
}
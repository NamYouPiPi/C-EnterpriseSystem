using POSSYSTEM.DataAccess;
using POSSYSTEM.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
namespace POSSYSTEM.DAL
{
    public class SaleDAL
    {
        private readonly Connection dbhelper = new Connection();
        public int InsertSaleHeader(Sale s)
        {
            var con = dbhelper.GetConnection();
            using (var cmd = new SqlCommand("InsertSaleHeader", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@SaleDate", s.SaleDATE);
                cmd.Parameters.AddWithValue("@CustomerId",s.CustomerId);
                cmd.Parameters.AddWithValue("@EmployeeId" , s.EmployeeId);
                cmd.Parameters.AddWithValue("@TotalAmount", s.TotalAmount);
                cmd.Parameters.AddWithValue("@CreatedAt", s.CreatedAt);

                var saleIdParam = new SqlParameter("@SaleId", SqlDbType.Int) { Direction = ParameterDirection.Output };
                cmd.Parameters.Add(saleIdParam);

                con.Open();
                cmd.ExecuteNonQuery();
                return Convert.ToInt32(saleIdParam.Value);
            }
        }
    }

}

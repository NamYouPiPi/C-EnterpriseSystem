using Microsoft.Reporting.WinForms;
using POSSYSTEM.Data;
using POSSYSTEM.DataAccess;
using POSSYSTEM.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POSSYSTEM.DAL
{
    
public class CustomerDAL : ContactPersonDAL  
    {
        Connection conn = new Connection();
        public override int Save(PersonContact person)
        {
            int contactId = base.Save(person);

            var customer = person as Customers;
            if (customer == null) throw new Exception("Invalid Customer object");

            using (SqlConnection con = conn.GetConnection())
            {
                if (con.State != ConnectionState.Open)
                    con.Open();

                using (SqlCommand cmd = new SqlCommand("sp_InsertCustomer", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ContactId", contactId);
                    cmd.Parameters.AddWithValue("@CustomerCode", customer.CustomerCode);
                    cmd.Parameters.AddWithValue("@CustomerPoint", customer.CustomerPoint);
                    cmd.Parameters.AddWithValue("@Status", customer.Status);
                    cmd.Parameters.AddWithValue("@CreateAt", customer.CreateAt);

                    cmd.ExecuteNonQuery();
                }
            }

            return contactId;
        }
        public DataTable GetlistCustomers()
        {
            return conn.ExecuteStoredProcedure("dbo.sp_getlist_customers");
           
        }
        public override int update(PersonContact c)
        {
            base.update(c); 
           Customers cs  =  (Customers)c;
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@id" , cs.ContactId),
                new SqlParameter("@csCode" , cs.CustomerCode),
                new SqlParameter("@csPoint" ,cs.CustomerPoint),
                new SqlParameter("@status" ,  cs.Status ),
        
            };
            var updateCustomer = conn.ExecuteNonQueryStoredProcedure("sp_update_customer", parameters);
            return updateCustomer;
        }

    



        public override int delete(int id)
        {
            base.delete(id);
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@id" , id),
            };
        var result = conn.ExecuteNonQueryStoredProcedure("dbo.sp_delete_customer", parameters);
           return result;
        }
        public ReportDataSource GetReportCustomer()
        {
            var con =conn.GetConnection();
            con.Open();
            SqlCommand cmd = new SqlCommand("sp_GetReportCustomer", con);
            cmd.CommandType = CommandType.StoredProcedure;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return new ReportDataSource("ReportCustomers", dt);
        }

    }
}


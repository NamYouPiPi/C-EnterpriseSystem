using Microsoft.Reporting.WinForms;
using Microsoft.ReportingServices.RdlExpressions.ExpressionHostObjectModel;
using POSSYSTEM.Data;
using POSSYSTEM.DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using POSSYSTEM.Report;
namespace POSSYSTEM.DAL
{
    public class EmpDAL : ContactPersonDAL
    {
       Connection conn = new Connection();  
        protected override string GetContactType()
        {
            return "Employee";
        }
        public List<Employees> GetAllEmployees()
        {
            SqlDataAdapter da = new SqlDataAdapter("dbo.sp_GetList_Employees", conn.GetConnection());
            DataTable dt = new DataTable();
            da.Fill(dt);
            var  emp = dt.AsEnumerable().Select(r => new Employees
            {

               ContactId = int.Parse(r[0].ToString()),  
                EmployeeCode = r[1].ToString(),
                FirstName = r[2].ToString(),
                LastName = r[3].ToString(),
                Phone = r[4].ToString(),
                Email = r[5].ToString(),
                Salary = decimal.Parse(r[6].ToString()),
                Position = r[7].ToString(),
                HireDate = DateTime.Parse(r[8].ToString()),
                Address = r[9].ToString(),
                Statuss = r[10].ToString(),
                CreateAt = DateTime.Parse(r[11].ToString()),
           
            }).ToList();

            return emp;
        }
        public DataTable GetListEmployee()
        {
            return conn.ExecuteStoredProcedure("dbo.sp_GetList_Employees");
        }

     

        public override int Save(PersonContact pc)
        {

            var contactId = base.Save(pc);
            Employees emp = (Employees)pc;
            emp.ContactId = contactId;
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@id", contactId),
                new SqlParameter("@empCode", emp.EmployeeCode),
                new SqlParameter("@salary", emp.Salary),
                new SqlParameter("@pos", emp.Position),
                new SqlParameter("@hiredate", emp.HireDate),
                new SqlParameter("@status", emp.Statuss),
                new SqlParameter("@cAt", emp.CreateAt)
            };

                conn.ExecuteNonQueryStoredProcedure("[sp_insert_Employees]", parameters);
            return contactId;
        }

        public override int update(PersonContact c)
        {
            base.update(c);
            Employees emp = (Employees)c;
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@id" , emp.ContactId),
                new SqlParameter("@empCode" , emp.EmployeeCode),
                new SqlParameter("@salary" , emp.Salary),
                new SqlParameter("@pos" , emp.Position),
                new SqlParameter("@hiredate" , emp.HireDate),
                new SqlParameter("@status" , emp.Statuss)
            };
            var updateEmployee = conn.ExecuteNonQueryStoredProcedure("sp_update_employee", parameters);
            return updateEmployee;

        }

        public override int delete(int id)
        {
             base.delete(id);
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@id" , id),
            };
             int result  = conn.ExecuteNonQueryStoredProcedure("dbo.SP_DELETE_EMPLOYEE", parameters);
            return result;
        }
        //reporting 

        public ReportDataSource GetReportEmployees()
        {
            var con = conn.GetConnection();
            if (con.State == ConnectionState.Closed) con.Open();
            SqlCommand cmd = new SqlCommand("dbo.SP_ReportEmployees", con);
            DataTable dt  = new DataTable();
            SqlDataAdapter da  = new SqlDataAdapter(cmd);
            da.Fill(dt);
            return new ReportDataSource("ReportEmployees", dt);
        }

        // Get total active employees
        public int GetTotalActiveEmployees()
        {
            const string sql = " SELECT COUNT(*) FROM Employees WHERE status = 1";
            var dbhelper = new Connection();    
            using (var con = dbhelper.GetConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                con.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }
    }
}

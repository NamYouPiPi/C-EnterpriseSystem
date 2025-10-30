using Microsoft.ReportingServices.ReportProcessing.ReportObjectModel;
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
    public class Auth
    {
        private readonly Connection dbhelper = new Connection();
        public DataTable GetAllAuth()
        {
            return dbhelper.ExecuteStoredProcedure("sp_GetAll_Auth");

        }

        public  int Authentication(Users u)
        {
            SqlParameter[] parameters = new SqlParameter[]
             {
               new SqlParameter("@name", u.UserName),
                new SqlParameter("@pwd", u.Password)
             };
            var result = dbhelper.ExecuteNonQueryStoredProcedure("sp_authentication", parameters);
            return result;
        }

       public int LogOut(string name)
        {
            SqlParameter[] parameters = new SqlParameter[]
             {
                new System.Data.SqlClient.SqlParameter("@name", name)
             };
            var result = dbhelper.ExecuteNonQueryStoredProcedure("sp_logout", parameters);
            return result;
        }



        public int ChangePassword(Users u)
        {
            SqlParameter[] parameters = new SqlParameter[]
             {
               new SqlParameter("@name", u.UserName),
                new SqlParameter("@pwd", u.Password)
             };
            var result = dbhelper.ExecuteNonQueryStoredProcedure("sp_change_password", parameters);
            return result;
        }

        public int ResetPassword(Users u)
        {
            SqlParameter[] parameters = new SqlParameter[]
             {
               new SqlParameter("@name", u.UserName),
                new SqlParameter("@pwd", u.Password)
             };
            var result = dbhelper.ExecuteNonQueryStoredProcedure("sp_reset_password", parameters);
            return result;
        }



        public int InsertAuth(Users u)
        {
            SqlParameter[] parameters = new SqlParameter[]
             {
               new SqlParameter("@name", u.UserName),
                new SqlParameter("@pwd", u.Password),
                new SqlParameter("@image", u.Image)
             };
            var result = dbhelper.ExecuteNonQueryStoredProcedure("sp_insert_auth", parameters);
            return result;
        }


        public DataTable GetListUsers()
        {
            return dbhelper.ExecuteStoredProcedure("sp_GetlistUser");
        }



    }
}

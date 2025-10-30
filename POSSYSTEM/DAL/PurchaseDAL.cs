using POSSYSTEM.Data;
using System;
using System.Data;
using System.Data.SqlClient;
using POSSYSTEM.Models;

namespace POSSYSTEM.DataAccess
{
    public class PurchaseDAL
    {
        private Connection dbHelper = new Connection();
        private Connection db = new Connection();

        public DataTable GetAllPurchase()
        {
            return dbHelper.ExecuteStoredProcedure("dbo.sp_Getlist_PurchaseDetail");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public DataTable GetAllPur()
        {
            return dbHelper.ExecuteStoredProcedure("dbo.sp_getall_Purchase");
        }
            public int InsertPurchase(Purchases p )
            {
            try
            {
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@SupplierId", p.SupplierId),
                    new SqlParameter("@EmployeeId", p.ContactId),
                    new SqlParameter("@PurchaseDate", p.PurchaseDate)
                };

                object result = db.ExecuteScalarStoredProcedure("Sp_InsertPurchase", parameters);
                return Convert.ToInt32(result);
            }
            catch (Exception)
            {
                return -1;
            }
             }

        public bool DeletePurchase(int purchaseId)
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@P_Id", purchaseId)
            };
            var result = dbHelper.ExecuteNonQueryStoredProcedure("dbo.Sp_DeletePurchase", parameters);
            return result > 0;
        }
    }
}

using POSSYSTEM.Data;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;

namespace POSSYSTEM.DataAccess
{
    public class PurchaseDetailDAL
    {
        private Connection db = new Connection();

        public DataTable GetAllPuchasedetail()
        {
            return db.ExecuteStoredProcedure("dbo.Sp_GetAllPurchaseDetail");
        }

        public int InsertPurchaseDetail(PurchaseDetail pd  )
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@PurchaseId", pd.PurchaseId),
                new SqlParameter("@ProductId", pd.ProductId),
                new SqlParameter("@Quantity", pd.Quantity),
                new SqlParameter("@CostPrice", pd.CostPrice),
                new SqlParameter("@Discount", pd.Discount)
            };

            int result = db.ExecuteNonQueryStoredProcedure("Sp_InsertPurchaseDetail", parameters);
            return result;
        }

        public int DeletePurchasedetail(int PurchaseDetailId)
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@PudId", PurchaseDetailId)
            };
            int rowAffect = db.ExecuteNonQueryStoredProcedure("dbo.Sp_DeletePurchaseDetail", parameters);
            return rowAffect;
        }
    }
}

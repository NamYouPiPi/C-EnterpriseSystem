using POSSYSTEM.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace POSSYSTEM.DataAccess
{
    public class SupplierDAL
    {
        private Connection Connection = new Connection();


        public DataTable GetAllSuppliers()
        {
            return Connection.ExecuteStoredProcedure("dbo.Sp_GetAllSupplier");
        }


        public int InsertSupplier(Suppliers Supplier)
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@name", Supplier.SupplierName),
                new SqlParameter("@phone", Supplier.SupplierPhone),
                new SqlParameter("@address", Supplier.SupplierEmail),
                new SqlParameter("@email", Supplier.SupplierAddress),
            };

            var result = Connection.ExecuteNonQueryStoredProcedure("dbo.sp_Insert_Suppliers", parameters);
            return result;
        }
        


        public List<Suppliers> GetListSuppliers()
        {
            List<Suppliers> suppliers = new List<Suppliers>();

            var con = Connection.GetConnection();
            using (SqlCommand cmd = new SqlCommand("dbo.Sp_GetAllSupplier", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Suppliers s = new Suppliers()
                        {
                            SupplierId = reader.IsDBNull(reader.GetOrdinal("S_Id")) ? 0 : reader.GetInt32(reader.GetOrdinal("S_Id")),
                            SupplierName = reader.IsDBNull(reader.GetOrdinal("S_Name")) ? string.Empty : reader["S_Name"].ToString(),
                            SupplierPhone = reader.IsDBNull(reader.GetOrdinal("S_Phone")) ? string.Empty : reader["S_Phone"].ToString(),
                            SupplierAddress = reader.IsDBNull(reader.GetOrdinal("S_Address")) ? string.Empty : reader["S_Address"].ToString(),
                            SupplierEmail = reader.IsDBNull(reader.GetOrdinal("S_Email")) ? string.Empty : reader["S_Email"].ToString(),
                        };
                        suppliers.Add(s);
                    }
                }
            }
            return suppliers;
        }

        public int UpdateSupplier(Suppliers Supplier)
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@S_Id", Supplier.SupplierId),
                new SqlParameter("@Name", Supplier.SupplierName),
                new SqlParameter("@Phone", Supplier.SupplierPhone),
                new SqlParameter("@Email", Supplier.SupplierEmail),
                new SqlParameter("@Address", Supplier.SupplierAddress)
  
            };
            var result = Connection.ExecuteNonQueryStoredProcedure("dbo.Sp_UpdateSupplier", parameters);
            return result;
        }

        public int DeleteSupplier(int SupplierId)
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Id", SupplierId)
            };
            var result = Connection.ExecuteNonQueryStoredProcedure("dbo.Sp_DeleteSupplier", parameters);
            return result;
        }
       public List<Suppliers> SearchSuppliers(string searchTerm)
        {
            List<Suppliers> suppliers = new List<Suppliers>();
            var con = Connection.GetConnection();
            using (SqlCommand cmd = new SqlCommand("dbo.sp_search_suppliers", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@SearchTerm", searchTerm);
                con.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Suppliers s = new Suppliers()
                        {
                            SupplierId = reader.IsDBNull(reader.GetOrdinal("S_Id")) ? 0 : reader.GetInt32(reader.GetOrdinal("S_Id")),
                            SupplierName = reader.IsDBNull(reader.GetOrdinal("S_Name")) ? string.Empty : reader["S_Name"].ToString(),
                            SupplierPhone = reader.IsDBNull(reader.GetOrdinal("S_Phone")) ? string.Empty : reader["S_Phone"].ToString(),
                            SupplierAddress = reader.IsDBNull(reader.GetOrdinal("S_Address")) ? string.Empty : reader["S_Address"].ToString(),
                            SupplierEmail = reader.IsDBNull(reader.GetOrdinal("S_Email")) ? string.Empty : reader["S_Email"].ToString(),
                        };
                        suppliers.Add(s);
                    }
                }
            }
            return suppliers;
        }
    }
}

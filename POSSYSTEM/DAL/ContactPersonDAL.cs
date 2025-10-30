using POSSYSTEM.Data;
using POSSYSTEM.DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POSSYSTEM.DAL
{
    public class ContactPersonDAL :PersonContact
    {
       Connection conn = new Connection();
        protected virtual string GetContactType()
        {
            return "Customer";
        }
        public virtual int  Save(PersonContact pc)
        {
           var con = conn.GetConnection();
             if(con.State != System.Data.ConnectionState.Open) con.Open();
            var cmd = new SqlCommand("sp_InsertPersonContact" , con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@FirstName", pc.FirstName);
            cmd.Parameters.AddWithValue("@LastName", pc.LastName);
            cmd.Parameters.AddWithValue("@Phone", pc.Phone);
            cmd.Parameters.AddWithValue("@Address", pc.Address);
            cmd.Parameters.AddWithValue("@mail", pc.Email);
            cmd.Parameters.AddWithValue("@ContactType", GetContactType());

            int contactId = Convert.ToInt32(cmd.ExecuteScalar());
            return contactId;

        }
        public virtual int  update(PersonContact c)
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@id" , c.ContactId),
                new SqlParameter("@fame" , c.FirstName),
                new SqlParameter("@lname" , c.LastName),
                new SqlParameter("@phone" , c.Phone),
                new SqlParameter("@mail" , c.Email),
                new SqlParameter("@add" , c.Address),
                new SqlParameter("@cType" , GetContactType())
            };
            var updateContact = conn.ExecuteNonQueryStoredProcedure("sp_update_contactPerson", parameters);
            return updateContact;
        }
        public virtual int delete(int id)
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@id" , id)
            };
            var deleteContact = conn.ExecuteNonQueryStoredProcedure("sp_delete_person", parameters);
            return deleteContact;
        }   
    }
}

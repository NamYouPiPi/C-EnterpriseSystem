using System;
using System.Data;
using System.Data.SqlClient;

namespace POSSYSTEM.DataAccess
{
    public class Connection
    {
        private string connectionstring = "Server = NAMYOU\\SQLEXPRESS01 ; Database = possystem; UID = sa; password = 123";
        public SqlConnection GetConnection()
        {
            return new SqlConnection(connectionstring);
        }
        public DataTable ExecuteStoredProcedure(string procedureName, SqlCommand[] parameters = null)
        {
            using (var connection = GetConnection())
            {
                using (var command = new SqlCommand(procedureName, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    if (parameters != null)
                    {
                        command.Parameters.AddRange(parameters);
                    }
                    var dataTable = new DataTable();
                    var adapter = new SqlDataAdapter(command);
                    if (connection.State == ConnectionState.Open) connection.Close();
                    adapter.Fill(dataTable);
                    return dataTable;
                }
            }
        }

        public int ExecuteNonQueryStoredProcedure(string procedureName, SqlParameter[] parameters = null)
        {
            using (var connection = GetConnection())
            using (var command = new SqlCommand(procedureName, connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                if (parameters != null)
                {
                    command.Parameters.AddRange(parameters);
                }

                connection.Open();
                return command.ExecuteNonQuery();
            }
        }

        public object ExecuteScalarStoredProcedure(string procedureName, SqlParameter[] parameters = null)
        {
            using (var connection = GetConnection())
            using (var command = new SqlCommand(procedureName, connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                if (parameters != null)
                {
                    command.Parameters.AddRange(parameters);
                }

                connection.Open();
                return command.ExecuteScalar();
            }
        }

        internal DataTable ExecuteStoredProcedure(string v, SqlParameter[] parameters)
        {
            throw new NotImplementedException();
        }
    }
}

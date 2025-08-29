using System;
using System.Data;
using System.Data.OracleClient;
using System.Configuration;

namespace WebApplication1.Database
{
    public class Data_ODP
    {
        public static OracleConnection dbConn { get; private set; }

        public static OracleConnection getConnection()
        {
            try
            {
                // Read the connection string from configuration
                string connString =ConfigurationManager.ConnectionStrings["DBConn"].ConnectionString;
                OracleConnection connection = new OracleConnection(connString);
                connection.Open();
                return connection;
            }
            catch (Exception ex)
            {
                return (OracleConnection)null;
            }
        }

        public static string CheckConnection() 
        {
            try
            {
                dbConn = getConnection(); // Attempt to get a connection
                if (dbConn != null && dbConn.State == ConnectionState.Open)
                {
                    dbConn.Close();
                    dbConn.Dispose();
                    return "OK"; // Connection successful
                }
                else
                    return "ERROR";
            }
            catch (Exception ex)
            {
                return "ERROR: " + ex.Message;
            }
        }
    }
}

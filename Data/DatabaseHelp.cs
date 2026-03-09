using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.EnterpriseServices;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Web;
using WebGrease.Activities;

namespace Billion_Banks.Data
{
    public class DatabaseHelp : IDisposable
    {
        public DatabaseHelp()
        {
        }
           private SqlConnection _connection;
        private bool _disposed = false;
        

        public string ConnectionString
        {
            get
            {
                return ConfigurationManager.ConnectionStrings["BillionBankConnection"].ConnectionString;
            }
        }
        public SqlConnection GetOpenConnection()
        {
            try
            {
                if (_connection == null)
                {
                    _connection = new SqlConnection(ConnectionString);
                    _connection.Open();
                }
                return _connection;
            }
            catch (Exception ex)
            {
                LogError("GetOpenConnection", ex);
                throw new Exception("Database connection has failed", ex);
            }

        }
        
        public int ExecuteNonQuery(string Sql, params SqlParameter[] parameters)
        {
            using (var connection = new SqlConnection(ConnectionString))
            {
                connection.Open();
                using (var command = new SqlCommand(Sql, connection))
                {
                    if (parameters != null)

                        command.Parameters.AddRange(parameters);
                    return command.ExecuteNonQuery();

                }
            }
        }
        
        public SqlDataReader ExecuteReader(string sql, params SqlParameter[] parameters)
        {
            var connection = new SqlConnection(ConnectionString);
            connection.Open();
            var command = new SqlCommand(sql, connection);
            if (parameters != null)
                command.Parameters.AddRange(parameters);
            return command.ExecuteReader(CommandBehavior.CloseConnection);

        }
        
        public object ExecuteScalar(string sql, params SqlParameter[] parameters)
        {
            using (var connection = new SqlConnection(ConnectionString))
            {
            
                    connection.Open();
                    using (var command = new SqlCommand(sql, connection))
                    {
                       if (parameters != null)
                        command.Parameters.AddRange(parameters);
                       return command.ExecuteScalar();
                    }
                
            }
        }
        
        
            private void LogError(string methodName, Exception ex)
        {
            try
            {
                string logPath = ConfigurationManager.AppSettings["LogFileDirectory"] ?? @"C:\BillionBankLogs\";
                System.IO.Directory.CreateDirectory(logPath);
                string logMessage = $"{DateTime.Now}: {methodName} - {ex.Message}\n";
                System.IO.File.AppendAllText(System.IO.Path.Combine(logPath, "errors.txt"), logMessage);
            }
            catch { }
         }
        
        public void Dispose()
        {
            if (!_disposed && _connection != null)
                _connection.Close();
            _connection.Dispose();
            _disposed = true;
        }
    }
}
   

        
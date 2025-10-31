using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

namespace Impounding.Data
{
    /// <summary>
    /// Database helper class for MSSQL Server operations
    /// Provides connection management, CRUD operations, and stored procedure execution
    /// </summary>
    public class DatabaseHelper : IDisposable
    {
        private SqlConnection _connection;
        private readonly string _connectionString;
        private static DatabaseHelper _instance;
        private static readonly object _lock = new object();

        // Singleton pattern for connection management
        public static DatabaseHelper Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                        {
                            _instance = new DatabaseHelper();
                        }
                    }
                }
                return _instance;
            }
        }

        private DatabaseHelper()
        {
            // Read connection string from App.config
            _connectionString = ConfigurationManager.ConnectionStrings["LTOImpoundingDB"]?.ConnectionString;
            
            if (string.IsNullOrEmpty(_connectionString))
            {
                // Fallback connection string if not in config
                _connectionString = "Server=localhost;Database=LTOImpoundingDB;Integrated Security=true;TrustServerCertificate=true;";
            }
        }

        public DatabaseHelper(string connectionString)
        {
            _connectionString = connectionString;
        }

        /// <summary>
        /// Opens a connection to the database
        /// </summary>
        private SqlConnection GetConnection()
        {
            if (_connection == null || _connection.State != ConnectionState.Open)
            {
                _connection = new SqlConnection(_connectionString);
                _connection.Open();
            }
            return _connection;
        }

        /// <summary>
        /// Tests database connection
        /// </summary>
        public bool TestConnection(out string errorMessage)
        {
            errorMessage = string.Empty;
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    return true;
                }
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        /// <summary>
        /// Executes a SELECT query and returns a DataTable
        /// </summary>
        public DataTable ExecuteQuery(string query, Dictionary<string, object> parameters = null)
        {
            DataTable dataTable = new DataTable();
            
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        if (parameters != null)
                        {
                            foreach (var param in parameters)
                            {
                                cmd.Parameters.AddWithValue(param.Key, param.Value ?? DBNull.Value);
                            }
                        }

                        conn.Open();
                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            adapter.Fill(dataTable);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error executing query: {ex.Message}", ex);
            }

            return dataTable;
        }

        /// <summary>
        /// Executes INSERT, UPDATE, DELETE commands
        /// </summary>
        public int ExecuteNonQuery(string query, Dictionary<string, object> parameters = null)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        if (parameters != null)
                        {
                            foreach (var param in parameters)
                            {
                                cmd.Parameters.AddWithValue(param.Key, param.Value ?? DBNull.Value);
                            }
                        }

                        conn.Open();
                        return cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error executing non-query: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Executes a query and returns a single value
        /// </summary>
        public object ExecuteScalar(string query, Dictionary<string, object> parameters = null)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        if (parameters != null)
                        {
                            foreach (var param in parameters)
                            {
                                cmd.Parameters.AddWithValue(param.Key, param.Value ?? DBNull.Value);
                            }
                        }

                        conn.Open();
                        return cmd.ExecuteScalar();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error executing scalar: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Executes a stored procedure and returns DataTable
        /// </summary>
        public DataTable ExecuteStoredProcedure(string procedureName, Dictionary<string, object> parameters = null)
        {
            DataTable dataTable = new DataTable();

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(procedureName, conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        if (parameters != null)
                        {
                            foreach (var param in parameters)
                            {
                                cmd.Parameters.AddWithValue(param.Key, param.Value ?? DBNull.Value);
                            }
                        }

                        conn.Open();
                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            adapter.Fill(dataTable);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error executing stored procedure '{procedureName}': {ex.Message}", ex);
            }

            return dataTable;
        }

        /// <summary>
        /// Executes a stored procedure with output parameters
        /// </summary>
        public Dictionary<string, object> ExecuteStoredProcedureWithOutput(
            string procedureName, 
            Dictionary<string, object> inputParameters, 
            List<string> outputParameterNames)
        {
            Dictionary<string, object> outputValues = new Dictionary<string, object>();

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(procedureName, conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        // Add input parameters
                        if (inputParameters != null)
                        {
                            foreach (var param in inputParameters)
                            {
                                cmd.Parameters.AddWithValue(param.Key, param.Value ?? DBNull.Value);
                            }
                        }

                        // Add output parameters
                        if (outputParameterNames != null)
                        {
                            foreach (var paramName in outputParameterNames)
                            {
                                SqlParameter outputParam = new SqlParameter(paramName, SqlDbType.Decimal)
                                {
                                    Direction = ParameterDirection.Output,
                                    Precision = 10,
                                    Scale = 2
                                };
                                cmd.Parameters.Add(outputParam);
                            }
                        }

                        conn.Open();
                        cmd.ExecuteNonQuery();

                        // Retrieve output values
                        if (outputParameterNames != null)
                        {
                            foreach (var paramName in outputParameterNames)
                            {
                                outputValues[paramName] = cmd.Parameters[paramName].Value;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error executing stored procedure with output '{procedureName}': {ex.Message}", ex);
            }

            return outputValues;
        }

        /// <summary>
        /// Begins a transaction
        /// </summary>
        public SqlTransaction BeginTransaction()
        {
            SqlConnection conn = GetConnection();
            return conn.BeginTransaction();
        }

        /// <summary>
        /// Executes multiple commands in a transaction
        /// </summary>
        public bool ExecuteTransaction(List<Tuple<string, Dictionary<string, object>>> commands, out string errorMessage)
        {
            errorMessage = string.Empty;
            SqlConnection conn = null;
            SqlTransaction transaction = null;

            try
            {
                conn = new SqlConnection(_connectionString);
                conn.Open();
                transaction = conn.BeginTransaction();

                foreach (var command in commands)
                {
                    using (SqlCommand cmd = new SqlCommand(command.Item1, conn, transaction))
                    {
                        if (command.Item2 != null)
                        {
                            foreach (var param in command.Item2)
                            {
                                cmd.Parameters.AddWithValue(param.Key, param.Value ?? DBNull.Value);
                            }
                        }
                        cmd.ExecuteNonQuery();
                    }
                }

                transaction.Commit();
                return true;
            }
            catch (Exception ex)
            {
                transaction?.Rollback();
                errorMessage = ex.Message;
                return false;
            }
            finally
            {
                transaction?.Dispose();
                conn?.Close();
                conn?.Dispose();
            }
        }

        /// <summary>
        /// Inserts audit log entry
        /// </summary>
        public void LogAudit(string tableName, int recordId, string action, int userId, string userEntityType, 
            string oldValue = null, string newValue = null, string ipAddress = null, string machineName = null)
        {
            string query = @"INSERT INTO AuditLog (TableName, RecordID, Action, UserID, UserEntityType, 
                           OldValue, NewValue, IPAddress, MachineName, ActionDate) 
                           VALUES (@TableName, @RecordID, @Action, @UserID, @UserEntityType, 
                           @OldValue, @NewValue, @IPAddress, @MachineName, GETDATE())";

            var parameters = new Dictionary<string, object>
            {
                { "@TableName", tableName },
                { "@RecordID", recordId },
                { "@Action", action },
                { "@UserID", userId },
                { "@UserEntityType", userEntityType },
                { "@OldValue", oldValue },
                { "@NewValue", newValue },
                { "@IPAddress", ipAddress },
                { "@MachineName", machineName ?? Environment.MachineName }
            };

            try
            {
                ExecuteNonQuery(query, parameters);
            }
            catch
            {
                // Silently fail audit logging to avoid breaking main operations
            }
        }

        /// <summary>
        /// Disposes the database connection
        /// </summary>
        public void Dispose()
        {
            if (_connection != null)
            {
                if (_connection.State == ConnectionState.Open)
                {
                    _connection.Close();
                }
                _connection.Dispose();
                _connection = null;
            }
        }

        /// <summary>
        /// Closes the connection
        /// </summary>
        public void Close()
        {
            Dispose();
        }
    }
}

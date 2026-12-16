using Microsoft.Data.SqlClient;
using System;
using DotNetEnv;

namespace PedrosCantinaLibrary.Repository
{
    public class DbConnection
    {
        private string _connectionString;
        public DbConnection()
        {
            Env.TraversePath().Load();

            _connectionString = Environment.GetEnvironmentVariable("CONNECTION_STRING")
                ?? throw new InvalidOperationException("CONNECTION_STRING environment variable is not set.");
        }
        public SqlConnection Connect()
        {
            if (string.IsNullOrWhiteSpace(_connectionString))
            {
                throw new InvalidOperationException("CONNECTION_STRING is missing.");
            }

            SqlConnection connection = new SqlConnection(_connectionString);
            connection.Open();
            return connection;
        }
    }
}
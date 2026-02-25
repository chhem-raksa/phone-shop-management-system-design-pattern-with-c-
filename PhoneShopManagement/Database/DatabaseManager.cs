// DatabaseManager.cs - Singleton Pattern
using System;
using Microsoft.Data.SqlClient;
namespace PhoneShopManagement.Database
{
    public sealed class DatabaseManager
    {
        private static DatabaseManager _instance;
        private static readonly object _lock = new object();
        private readonly string _connectionString;

        private DatabaseManager()
        {

            //_connectionString = @"Data Source=localhost;Database=PhoneShopDB;Integrated Security=true;";
            _connectionString = @"Data Source=localhost;Database=PhoneShopDB;Trusted_Connection=True;TrustServerCertificate=True";
        }

        public static DatabaseManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                        {
                            _instance = new DatabaseManager();
                        }
                    }
                }
                return _instance;
            }
        }

        public SqlConnection GetConnection()
        {
            return new SqlConnection(_connectionString);
        }

        public void TestConnection()
        {
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    conn.Open();
                    Console.WriteLine("Database connection successful!");
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to connect to database: " + ex.Message);
            }
        }
    }
}
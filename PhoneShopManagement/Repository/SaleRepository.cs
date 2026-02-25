// Repository/SaleRepository.cs
using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using PhoneShopManagement.Models;
using PhoneShopManagement.Database;

namespace PhoneShopManagement.Repository
{
    public class SaleRepository : IRepository<Sale>
    {
        public List<Sale> GetAll()
        {
            List<Sale> sales = new List<Sale>();
            string query = "SELECT * FROM Sales ORDER BY SaleDate DESC";

            using (SqlConnection conn = DatabaseManager.Instance.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    sales.Add(new Sale
                    {
                        SaleId = (int)reader["SaleId"],
                        PhoneId = (int)reader["PhoneId"],
                        Quantity = (int)reader["Quantity"],
                        TotalAmount = (decimal)reader["TotalAmount"],
                        SaleDate = (DateTime)reader["SaleDate"],
                        PaymentType = reader["PaymentType"].ToString(),
                        CustomerName = reader["CustomerName"].ToString(),
                        CustomerPhone = reader["CustomerPhone"].ToString()
                    });
                }
            }
            return sales;
        }

        public Sale GetById(int id)
        {
            string query = "SELECT * FROM Sales WHERE SaleId = @SaleId";
            Sale sale = null;

            using (SqlConnection conn = DatabaseManager.Instance.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@SaleId", id);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    sale = new Sale
                    {
                        SaleId = (int)reader["SaleId"],
                        PhoneId = (int)reader["PhoneId"],
                        Quantity = (int)reader["Quantity"],
                        TotalAmount = (decimal)reader["TotalAmount"],
                        SaleDate = (DateTime)reader["SaleDate"],
                        PaymentType = reader["PaymentType"].ToString(),
                        CustomerName = reader["CustomerName"].ToString(),
                        CustomerPhone = reader["CustomerPhone"].ToString()
                    };
                }
            }
            return sale;
        }

        public bool Add(Sale entity)
        {
            string query = @"INSERT INTO Sales (PhoneId, Quantity, TotalAmount, SaleDate, PaymentType, CustomerName, CustomerPhone) 
                            VALUES (@PhoneId, @Quantity, @TotalAmount, @SaleDate, @PaymentType, @CustomerName, @CustomerPhone);
                            SELECT CAST(SCOPE_IDENTITY() as int)";

            using (SqlConnection conn = DatabaseManager.Instance.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@PhoneId", entity.PhoneId);
                cmd.Parameters.AddWithValue("@Quantity", entity.Quantity);
                cmd.Parameters.AddWithValue("@TotalAmount", entity.TotalAmount);
                cmd.Parameters.AddWithValue("@SaleDate", entity.SaleDate);
                cmd.Parameters.AddWithValue("@PaymentType", entity.PaymentType);
                cmd.Parameters.AddWithValue("@CustomerName", entity.CustomerName);
                cmd.Parameters.AddWithValue("@CustomerPhone", entity.CustomerPhone);

                conn.Open();
                entity.SaleId = (int)cmd.ExecuteScalar();
                return entity.SaleId > 0;
            }
        }

        public bool Update(Sale entity)
        {
            string query = @"UPDATE Sales SET PhoneId = @PhoneId, Quantity = @Quantity, 
                            TotalAmount = @TotalAmount, SaleDate = @SaleDate, PaymentType = @PaymentType,
                            CustomerName = @CustomerName, CustomerPhone = @CustomerPhone 
                            WHERE SaleId = @SaleId";

            using (SqlConnection conn = DatabaseManager.Instance.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@SaleId", entity.SaleId);
                cmd.Parameters.AddWithValue("@PhoneId", entity.PhoneId);
                cmd.Parameters.AddWithValue("@Quantity", entity.Quantity);
                cmd.Parameters.AddWithValue("@TotalAmount", entity.TotalAmount);
                cmd.Parameters.AddWithValue("@SaleDate", entity.SaleDate);
                cmd.Parameters.AddWithValue("@PaymentType", entity.PaymentType);
                cmd.Parameters.AddWithValue("@CustomerName", entity.CustomerName);
                cmd.Parameters.AddWithValue("@CustomerPhone", entity.CustomerPhone);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Delete(int id)
        {
            string query = "DELETE FROM Sales WHERE SaleId = @SaleId";

            using (SqlConnection conn = DatabaseManager.Instance.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@SaleId", id);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public List<Sale> GetSalesByDateRange(DateTime startDate, DateTime endDate)
        {
            List<Sale> sales = new List<Sale>();
            string query = "SELECT * FROM Sales WHERE SaleDate BETWEEN @StartDate AND @EndDate ORDER BY SaleDate DESC";

            using (SqlConnection conn = DatabaseManager.Instance.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@StartDate", startDate);
                cmd.Parameters.AddWithValue("@EndDate", endDate);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    sales.Add(new Sale
                    {
                        SaleId = (int)reader["SaleId"],
                        PhoneId = (int)reader["PhoneId"],
                        Quantity = (int)reader["Quantity"],
                        TotalAmount = (decimal)reader["TotalAmount"],
                        SaleDate = (DateTime)reader["SaleDate"],
                        PaymentType = reader["PaymentType"].ToString(),
                        CustomerName = reader["CustomerName"].ToString(),
                        CustomerPhone = reader["CustomerPhone"].ToString()
                    });
                }
            }
            return sales;
        }
    }
}
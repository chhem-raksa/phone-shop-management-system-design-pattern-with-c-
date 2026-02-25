using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using PhoneShopManagement.Models;
using PhoneShopManagement.Database;

namespace PhoneShopManagement.Repository
{
    public class InstallmentRepository : IRepository<Installment>
    {
        public List<Installment> GetAll()
        {
            List<Installment> installments = new List<Installment>();
            string query = "SELECT * FROM Installments ORDER BY StartDate DESC";

            using (SqlConnection conn = DatabaseManager.Instance.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    installments.Add(new Installment
                    {
                        InstallmentId = (int)reader["InstallmentId"],
                        SaleId = (int)reader["SaleId"],
                        TotalAmount = (decimal)reader["TotalAmount"],
                        MonthsDuration = (int)reader["MonthsDuration"],
                        MonthlyPayment = (decimal)reader["MonthlyPayment"],
                        InterestRate = (decimal)reader["InterestRate"],
                        StartDate = (DateTime)reader["StartDate"],
                        Status = reader["Status"].ToString()
                    });
                }
            }
            return installments;
        }

        public Installment GetById(int id)
        {
            string query = "SELECT * FROM Installments WHERE InstallmentId = @Id";
            Installment installment = null;

            using (SqlConnection conn = DatabaseManager.Instance.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    installment = new Installment
                    {
                        InstallmentId = (int)reader["InstallmentId"],
                        SaleId = (int)reader["SaleId"],
                        TotalAmount = (decimal)reader["TotalAmount"],
                        MonthsDuration = (int)reader["MonthsDuration"],
                        MonthlyPayment = (decimal)reader["MonthlyPayment"],
                        InterestRate = (decimal)reader["InterestRate"],
                        StartDate = (DateTime)reader["StartDate"],
                        Status = reader["Status"].ToString()
                    };
                }
            }
            return installment;
        }

        public bool Add(Installment entity)
        {
            string query = @"INSERT INTO Installments (SaleId, TotalAmount, MonthsDuration, 
                            MonthlyPayment, InterestRate, StartDate, Status) 
                            VALUES (@SaleId, @TotalAmount, @MonthsDuration, @MonthlyPayment, 
                            @InterestRate, @StartDate, @Status)";

            using (SqlConnection conn = DatabaseManager.Instance.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@SaleId", entity.SaleId);
                cmd.Parameters.AddWithValue("@TotalAmount", entity.TotalAmount);
                cmd.Parameters.AddWithValue("@MonthsDuration", entity.MonthsDuration);
                cmd.Parameters.AddWithValue("@MonthlyPayment", entity.MonthlyPayment);
                cmd.Parameters.AddWithValue("@InterestRate", entity.InterestRate);
                cmd.Parameters.AddWithValue("@StartDate", entity.StartDate);
                cmd.Parameters.AddWithValue("@Status", entity.Status);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Update(Installment entity)
        {
            string query = @"UPDATE Installments SET SaleId = @SaleId, TotalAmount = @TotalAmount, 
                            MonthsDuration = @MonthsDuration, MonthlyPayment = @MonthlyPayment, 
                            InterestRate = @InterestRate, StartDate = @StartDate, Status = @Status 
                            WHERE InstallmentId = @Id";

            using (SqlConnection conn = DatabaseManager.Instance.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", entity.InstallmentId);
                cmd.Parameters.AddWithValue("@SaleId", entity.SaleId);
                cmd.Parameters.AddWithValue("@TotalAmount", entity.TotalAmount);
                cmd.Parameters.AddWithValue("@MonthsDuration", entity.MonthsDuration);
                cmd.Parameters.AddWithValue("@MonthlyPayment", entity.MonthlyPayment);
                cmd.Parameters.AddWithValue("@InterestRate", entity.InterestRate);
                cmd.Parameters.AddWithValue("@StartDate", entity.StartDate);
                cmd.Parameters.AddWithValue("@Status", entity.Status);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Delete(int id)
        {
            string query = "DELETE FROM Installments WHERE InstallmentId = @Id";

            using (SqlConnection conn = DatabaseManager.Instance.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
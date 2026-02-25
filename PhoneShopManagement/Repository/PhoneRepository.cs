using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using PhoneShopManagement.Models;
using PhoneShopManagement.Database;

namespace PhoneShopManagement.Repository
{
    public class PhoneRepository : IRepository<Phone>
    {
        public List<Phone> GetAll()
        {
            List<Phone> phones = new List<Phone>();
            string query = "SELECT * FROM Phones";

            using (SqlConnection conn = DatabaseManager.Instance.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    phones.Add(new Phone
                    {
                        PhoneId = (int)reader["PhoneId"],
                        Model = reader["Model"].ToString(),
                        Brand = reader["Brand"].ToString(),
                        Price = (decimal)reader["Price"],
                        StockQuantity = (int)reader["StockQuantity"],
                        Specifications = reader["Specifications"].ToString(),
                        ImportDate = (DateTime)reader["ImportDate"]
                    });
                }
            }
            return phones;
        }

        public Phone GetById(int id)
        {
            string query = "SELECT * FROM Phones WHERE PhoneId = @PhoneId";
            Phone phone = null;

            using (SqlConnection conn = DatabaseManager.Instance.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@PhoneId", id);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    phone = new Phone
                    {
                        PhoneId = (int)reader["PhoneId"],
                        Model = reader["Model"].ToString(),
                        Brand = reader["Brand"].ToString(),
                        Price = (decimal)reader["Price"],
                        StockQuantity = (int)reader["StockQuantity"],
                        Specifications = reader["Specifications"].ToString(),
                        ImportDate = (DateTime)reader["ImportDate"]
                    };
                }
            }
            return phone;
        }

        public bool Add(Phone entity)
        {
            string query = @"INSERT INTO Phones (Model, Brand, Price, StockQuantity, Specifications, ImportDate) 
                            VALUES (@Model, @Brand, @Price, @StockQuantity, @Specifications, @ImportDate)";

            using (SqlConnection conn = DatabaseManager.Instance.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Model", entity.Model);
                cmd.Parameters.AddWithValue("@Brand", entity.Brand);
                cmd.Parameters.AddWithValue("@Price", entity.Price);
                cmd.Parameters.AddWithValue("@StockQuantity", entity.StockQuantity);
                cmd.Parameters.AddWithValue("@Specifications", entity.Specifications);
                cmd.Parameters.AddWithValue("@ImportDate", entity.ImportDate);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Update(Phone entity)
        {
            string query = @"UPDATE Phones SET Model = @Model, Brand = @Brand, Price = @Price, 
                            StockQuantity = @StockQuantity, Specifications = @Specifications, 
                            ImportDate = @ImportDate WHERE PhoneId = @PhoneId";

            using (SqlConnection conn = DatabaseManager.Instance.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@PhoneId", entity.PhoneId);
                cmd.Parameters.AddWithValue("@Model", entity.Model);
                cmd.Parameters.AddWithValue("@Brand", entity.Brand);
                cmd.Parameters.AddWithValue("@Price", entity.Price);
                cmd.Parameters.AddWithValue("@StockQuantity", entity.StockQuantity);
                cmd.Parameters.AddWithValue("@Specifications", entity.Specifications);
                cmd.Parameters.AddWithValue("@ImportDate", entity.ImportDate);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Delete(int id)
        {
            string query = "DELETE FROM Phones WHERE PhoneId = @PhoneId";

            using (SqlConnection conn = DatabaseManager.Instance.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@PhoneId", id);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool UpdateStock(int phoneId, int quantityChange)
        {
            string query = "UPDATE Phones SET StockQuantity = StockQuantity + @Change WHERE PhoneId = @PhoneId";

            using (SqlConnection conn = DatabaseManager.Instance.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@PhoneId", phoneId);
                cmd.Parameters.AddWithValue("@Change", quantityChange);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
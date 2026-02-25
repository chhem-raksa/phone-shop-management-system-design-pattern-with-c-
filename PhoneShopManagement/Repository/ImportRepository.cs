using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using PhoneShopManagement.Models;
using PhoneShopManagement.Database;

namespace PhoneShopManagement.Repository
{
    public class ImportRepository : IRepository<ImportRecord>
    {
        public List<ImportRecord> GetAll()
        {
            List<ImportRecord> imports = new List<ImportRecord>();
            string query = "SELECT * FROM ImportRecords ORDER BY ImportDate DESC";

            using (SqlConnection conn = DatabaseManager.Instance.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    imports.Add(new ImportRecord
                    {
                        ImportId = (int)reader["ImportId"],
                        PhoneId = (int)reader["PhoneId"],
                        Quantity = (int)reader["Quantity"],
                        UnitCost = (decimal)reader["UnitCost"],
                        TotalCost = (decimal)reader["TotalCost"],
                        ImportDate = (DateTime)reader["ImportDate"],
                        Supplier = reader["Supplier"].ToString()
                    });
                }
            }
            return imports;
        }

        public ImportRecord GetById(int id)
        {
            string query = "SELECT * FROM ImportRecords WHERE ImportId = @Id";
            ImportRecord import = null;

            using (SqlConnection conn = DatabaseManager.Instance.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    import = new ImportRecord
                    {
                        ImportId = (int)reader["ImportId"],
                        PhoneId = (int)reader["PhoneId"],
                        Quantity = (int)reader["Quantity"],
                        UnitCost = (decimal)reader["UnitCost"],
                        TotalCost = (decimal)reader["TotalCost"],
                        ImportDate = (DateTime)reader["ImportDate"],
                        Supplier = reader["Supplier"].ToString()
                    };
                }
            }
            return import;
        }

        public bool Add(ImportRecord entity)
        {
            string query = @"INSERT INTO ImportRecords (PhoneId, Quantity, UnitCost, TotalCost, 
                            ImportDate, Supplier) VALUES (@PhoneId, @Quantity, @UnitCost, 
                            @TotalCost, @ImportDate, @Supplier)";

            using (SqlConnection conn = DatabaseManager.Instance.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@PhoneId", entity.PhoneId);
                cmd.Parameters.AddWithValue("@Quantity", entity.Quantity);
                cmd.Parameters.AddWithValue("@UnitCost", entity.UnitCost);
                cmd.Parameters.AddWithValue("@TotalCost", entity.TotalCost);
                cmd.Parameters.AddWithValue("@ImportDate", entity.ImportDate);
                cmd.Parameters.AddWithValue("@Supplier", entity.Supplier);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Update(ImportRecord entity)
        {
            string query = @"UPDATE ImportRecords SET PhoneId = @PhoneId, Quantity = @Quantity, 
                            UnitCost = @UnitCost, TotalCost = @TotalCost, ImportDate = @ImportDate, 
                            Supplier = @Supplier WHERE ImportId = @Id";

            using (SqlConnection conn = DatabaseManager.Instance.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", entity.ImportId);
                cmd.Parameters.AddWithValue("@PhoneId", entity.PhoneId);
                cmd.Parameters.AddWithValue("@Quantity", entity.Quantity);
                cmd.Parameters.AddWithValue("@UnitCost", entity.UnitCost);
                cmd.Parameters.AddWithValue("@TotalCost", entity.TotalCost);
                cmd.Parameters.AddWithValue("@ImportDate", entity.ImportDate);
                cmd.Parameters.AddWithValue("@Supplier", entity.Supplier);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Delete(int id)
        {
            string query = "DELETE FROM ImportRecords WHERE ImportId = @Id";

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
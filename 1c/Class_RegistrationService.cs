using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1c
{
    public class Class_RegistrationService
    {
        private readonly string _connectionString;

        public Class_RegistrationService(string connectionString)
        {
            _connectionString = connectionString;
            Class_DBHelper.EnsureUsersTableExists(connectionString);

        }
        public bool IsEmailExists(string email)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                string query = "SELECT COUNT(*) FROM Users WHERE Email = @Email";
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@Email", email);
                    int count = (int)cmd.ExecuteScalar();
                    return count > 0;
                }
            }
        }

        public bool isUserExists()
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                string query = "SELECT COUNT(*) FROM Users";
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    int count = (int)cmd.ExecuteScalar();
                    return count > 0;
                }
            }
        }


        public bool RegisterUser(string name, string email, string password)
        {
            if (IsEmailExists(email))
                return false; // Такой email уже зарегистрирован

            string hashedPassword = Class_PasswordHasher.Hash(password);
            DateTime createdAt = DateTime.Now;

            bool isFirstUser = !IsAnyUserExists();

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                string insertQuery = @"
        INSERT INTO Users (Name, Email, PasswordHash, CreatedAt, IsApproved)
        VALUES (@Name, @Email, @PasswordHash, @CreatedAt, @IsApproved)";

                using (SqlCommand cmd = new SqlCommand(insertQuery, connection))
                {
                    cmd.Parameters.AddWithValue("@Name", name);
                    cmd.Parameters.AddWithValue("@Email", email);
                    cmd.Parameters.AddWithValue("@PasswordHash", hashedPassword);
                    cmd.Parameters.AddWithValue("@CreatedAt", createdAt);
                    cmd.Parameters.AddWithValue("@IsApproved", isFirstUser ? 1 : 0);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        private bool IsAnyUserExists()
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                string query = "SELECT COUNT(*) FROM Users";
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    int count = (int)cmd.ExecuteScalar();
                    return count > 0;
                }
            }
        }

    }
}

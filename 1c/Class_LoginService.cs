using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1c
{
    public class Class_LoginService
    {
        private readonly string _connectionString;

        public Class_LoginService(string connectionString)
        {
            _connectionString = connectionString;
        }

        public bool Authenticate(string email, string password, out int userId, out string userName, out bool isAdmin, out bool isApproved)
        {
            userId = -1;
            userName = null;
            isAdmin = false;
            isApproved = false;

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "SELECT Id, Name, PasswordHash, IsApproved FROM Users WHERE Email = @Email";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Email", email);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string storedHash = reader.GetString(reader.GetOrdinal("PasswordHash"));
                            bool approved = reader.GetBoolean(reader.GetOrdinal("IsApproved"));

                            if (!Class_PasswordHasher.Verify(password, storedHash))
                                return false;

                            userId = reader.GetInt32(reader.GetOrdinal("Id"));
                            userName = reader.GetString(reader.GetOrdinal("Name"));
                            isApproved = approved;
                            isAdmin = IsFirstUser(userId);

                            return true;
                        }
                    }
                }
            }

            return false;
        }

        private bool IsFirstUser(int userId)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "SELECT MIN(Id) FROM Users";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    int minId = (int)cmd.ExecuteScalar();
                    return userId == minId;
                }
            }
        }
    }
}
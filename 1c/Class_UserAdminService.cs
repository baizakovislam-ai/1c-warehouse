using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1c
{
    public class Class_UserAdminService
    {
        private readonly string _connectionString;

        // этот класс делает грязь
        // шутка, здесь админ дает разрешение на использование приложения 
        // для недавно зарегистрированных пользователей
        public Class_UserAdminService(string connectionString)
        {
            _connectionString = connectionString;
        }

        public DataTable GetAllUsers()
        {
            DataTable users = new DataTable();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "SELECT Id, Name, Email, CreatedAt, IsApproved FROM Users ORDER BY CreatedAt";
                using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
                {
                    adapter.Fill(users);
                }
            }

            return users;
        }

        public bool ApproveUser(int userId, int currentAdminId)
        {
            if (userId == currentAdminId)
                return false; // Нельзя одобрить самого себя,
                              // если он не д3бilchik конечно

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "UPDATE Users SET IsApproved = 1 WHERE Id = @UserId";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool DeleteUser(int userId, int currentAdminId)
        {
            if (userId == currentAdminId)
                return false; // админ ведь не может удалить себя УАХАХАХАХА ХА-ХА-ХАААА

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "DELETE FROM Users WHERE Id = @UserId";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}
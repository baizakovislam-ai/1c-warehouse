using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;



namespace _1c
{
    // Класс для добавление, удаление и
    // редактирование данных таблиц 
    public class Class_InventoryManager
    {

        private readonly string _connectionString;
        private readonly HashSet<string> _systemTables = new HashSet<string> { "Users", "ColumnMetadata" };

        public Class_InventoryManager(string connectionString)
        {
            _connectionString = connectionString;
        }

        public string getConnectionString()
        {
            return _connectionString;
        }

        private bool TableHasIdColumn(string tableName)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "SELECT COUNT(*) FROM sys.columns WHERE object_id = OBJECT_ID(@tableName) AND name = 'Id'";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@tableName", tableName);
                    int count = (int)cmd.ExecuteScalar();
                    return count > 0;
                }
            }
        }

        // нельзя трогать системные таблицы!

        public bool IsSystemTable(string tableName)
        {
            return _systemTables.Contains(tableName);
        }

        public List<string> GetUserTables()
        {
            var tables = new List<string>();
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = @"SELECT name FROM sys.tables WHERE name NOT IN ('Users', 'ColumnMetadata', 'ColumnMeta')";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        tables.Add(reader.GetString(0));
                    }
                }
            }

            return tables;
        }

        public bool AddEntry(string tableName, Dictionary<string, object> values)
        {
            if (IsSystemTable(tableName)) return false;

            // Явно исключаем поле Id из вставки, если вдруг оно есть
            var filteredValues = values
                .Where(kv => !string.Equals(kv.Key, "Id", StringComparison.OrdinalIgnoreCase))
                .ToDictionary(kv => kv.Key, kv => kv.Value);

            if (filteredValues.Count == 0) return false;

            var columns = string.Join(", ", filteredValues.Keys.Select(k => $"[{k}]"));
            var parameters = string.Join(", ", filteredValues.Keys.Select(k => $"@{k}"));

            string query = $"INSERT INTO [{tableName}] ({columns}) VALUES ({parameters})";

            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                foreach (var pair in filteredValues)
                {
                    cmd.Parameters.AddWithValue("@" + pair.Key, pair.Value ?? DBNull.Value);
                }

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool UpdateRecord(string tableName, int id, Dictionary<string, object> updatedValues)
        {
            if (IsSystemTable(tableName)) return false;
            if (updatedValues.Count == 0) return false;

            var setClause = string.Join(", ", updatedValues.Keys.Select(k => $"[{k}] = @{k}"));

            string query = $"UPDATE [{tableName}] SET {setClause} WHERE Id = @Id";

            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                foreach (var pair in updatedValues)
                    cmd.Parameters.AddWithValue("@" + pair.Key, pair.Value);
                cmd.Parameters.AddWithValue("@Id", id);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool UpdateQuantity(string tableName, int id, decimal newQty)
        {
            if (IsSystemTable(tableName)) return false;

            string quantityColumn = GetSpecialColumn(tableName, "IsQuantity");
            if (string.IsNullOrEmpty(quantityColumn)) return false;

            string query = $"UPDATE [{tableName}] SET [{quantityColumn}] = @Qty WHERE Id = @Id";
            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Qty", newQty);
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
        public bool DeleteRecord(string tableName, int id)
        {
            if (IsSystemTable(tableName)) return false;
            if (!TableHasIdColumn(tableName)) return false; 

            string query = $"DELETE FROM [{tableName}] WHERE Id = @Id";

            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }


        private string GetSpecialColumn(string tableName, string flagColumn)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = @"SELECT ColumnName FROM ColumnMetadata WHERE TableName = @TableName AND " + flagColumn + " = 1";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@TableName", tableName);
                    object result = cmd.ExecuteScalar();
                    return result?.ToString();
                }
            }
        }
        public string GetQuantityColumnName(string tableName)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "SELECT ColumnName FROM ColumnMetadata WHERE TableName = @table AND IncludeInReports = 1";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@table", tableName);
                    var result = cmd.ExecuteScalar();
                    return result?.ToString() ?? null;
                }
            }
        }

    }
}

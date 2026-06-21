using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace _1c
{

    // данный класс генерирует и записывает в json файл строку подключения к БД
    // При последующем использовании приложения строка подключения будет считываться
    // с config.json
    public class DB_Config
    {
        public string ConnectionString { get; set; }
    }

    public static class Class_GenerationConnectionString
    {
        private static readonly string AppFolder =
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "MyWarehouseApp");

        private static readonly string ConfigFilePath = Path.Combine(AppFolder, "config.json");

        public static string GetOrCreateConnectionString()
        {
            // Попытка прочитать из файла
            if (File.Exists(ConfigFilePath))
            {
                string json = File.ReadAllText(ConfigFilePath);
                var config = JsonConvert.DeserializeObject<DB_Config>(json);
                if (config != null && TestConnection(config.ConnectionString))
                {
                    return config.ConnectionString;
                }
            }

            // Создаем базу данных, если ее нет
            Class_DBHelper.EnsureWarehouseDatabaseExists("localhost\\SQLEXPRESS");

            // Создаем новую строку подключения
            string defaultConnectionString = "Server=localhost\\SQLEXPRESS;Database=warehouse;Integrated Security=True;";

            if (!Directory.Exists(AppFolder))
                Directory.CreateDirectory(AppFolder);

            var newConfig = new DB_Config { ConnectionString = defaultConnectionString };
            string newJson = JsonConvert.SerializeObject(newConfig, Formatting.Indented);
            File.WriteAllText(ConfigFilePath, newJson);

            return defaultConnectionString;
        }

        public static bool TestConnection(string connectionString)
        {
            try
            {
                using (var conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}
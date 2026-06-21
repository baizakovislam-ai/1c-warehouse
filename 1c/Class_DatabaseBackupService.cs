using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _1c
{

    // не работает! НЕ ТРОГАТЬ!!!!!!!!!!!!!!!!!!!!!!!!
    // !!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
    // !!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
    
    public class Class_DatabaseBackupService
    {
        private readonly string _connectionString;
        private const string _databaseName = "warehouse";

        public Class_DatabaseBackupService(string connectionString)
        {
            _connectionString = connectionString;
        }

        public bool BackupDatabase()
        {
            string backupPath = @"""C:\Program Files\Microsoft SQL Server\MSSQL16.SQLEXPRESS\MSSQL\Backup""";

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();

                    string query = $@"
                BACKUP DATABASE [{_databaseName}]
                TO DISK = N'{backupPath}'
                WITH FORMAT, INIT, NAME = N'{_databaseName}_FullBackup', SKIP";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при создании копии БД:\n" + ex.Message);
                return false;
            }
        }

        public bool RestoreDatabase(string backupPath)
        {
            try
            {
                var masterConnection = new SqlConnectionStringBuilder(_connectionString)
                {
                    InitialCatalog = "master"
                }.ToString();

                using (SqlConnection conn = new SqlConnection(masterConnection))
                {
                    conn.Open();

                    string safePath = backupPath.Replace("\\", "\\\\");

                    using (SqlCommand cmd = new SqlCommand(
                        $"ALTER DATABASE [{_databaseName}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;", conn))
                    {
                        cmd.ExecuteNonQuery();
                    }

                    using (SqlCommand cmd = new SqlCommand(
                        $"RESTORE DATABASE [{"warehouse"}] FROM DISK = N'{safePath}' WITH REPLACE;", conn))
                    {
                        cmd.ExecuteNonQuery();
                    }

                    using (SqlCommand cmd = new SqlCommand(
                        $"ALTER DATABASE [{_databaseName}] SET MULTI_USER;", conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка при восстановлении БД: " + ex.Message);
                return false;
            }
        }

    }
}



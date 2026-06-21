using System.Data.SqlClient;


namespace _1c
{

    // Данный класс DB_Helper предназначен для автоматического
    // создание БД, в случае, если при установке приложение БД не был скачан.
    public class Class_DBHelper
    {
        public static void EnsureWarehouseDatabaseExists(string serverName)
        {
            string databaseName = "warehouse";

            string masterConnectionString = $"Server={serverName};Database=master;Integrated Security=True;";
            using (SqlConnection connection = new SqlConnection(masterConnectionString))
            {
                connection.Open();
                string checkDBQuery = $@"
                IF DB_ID(N'{databaseName}') IS NULL
                BEGIN 
                CREATE DATABASE [{databaseName}];
                
                END;";

                using (SqlCommand command = new SqlCommand(checkDBQuery, connection))
                {
                    command.ExecuteNonQuery();
                }
            }

        }

        public static void EnsureColumnMetadataTableExists(string connectionString)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = @"
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'ColumnMetadata')
BEGIN
    CREATE TABLE ColumnMetadata (
        TableName NVARCHAR(100),
        ColumnName NVARCHAR(100),
        IsPrice BIT,
        IsEditable BIT,
        IncludeInReports BIT
    );
END";

                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }


        public static void EnsureUsersTableExists(string connectionString)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string checkTableQuery = @"
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Users')
BEGIN
    CREATE TABLE Users
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Email NVARCHAR(255) NOT NULL UNIQUE,
        PasswordHash NVARCHAR(500) NOT NULL,
        Name NVARCHAR(100) NOT NULL,
        ResetCode NVARCHAR(10) NULL,
        ResetCodeCreatedAt DATETIME NULL,
        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
        IsApproved BIT NOT NULL DEFAULT 0
    );
END
ELSE
BEGIN
    IF NOT EXISTS (
        SELECT * FROM sys.columns
        WHERE Name = N'IsApproved' AND Object_ID = Object_ID(N'Users')
    )
    BEGIN
        ALTER TABLE Users ADD IsApproved BIT NOT NULL DEFAULT 0;
    END
END";

                using (SqlCommand command = new SqlCommand(checkTableQuery, connection))
                {
                    command.ExecuteNonQuery();
                }
            }
        }


    }
}
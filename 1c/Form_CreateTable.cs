using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _1c
{

    // Форма для создание пользовательских таблиц
    public partial class Form_CreateTable : Form
    {
        public Form_CreateTable()
        {
            string conn = Class_GenerationConnectionString.GetOrCreateConnectionString();
            Class_DBHelper.EnsureColumnMetadataTableExists(conn);
            InitializeComponent();
            SetupDataGridView();
        }

        private List<string> GetAllTableColumns(string connectionString)
        {
            var result = new List<string>();
            
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = @"
            SELECT TABLE_NAME, COLUMN_NAME
            FROM INFORMATION_SCHEMA.COLUMNS
            WHERE TABLE_CATALOG = DB_NAME() AND TABLE_SCHEMA = 'dbo'
            ORDER BY TABLE_NAME, ORDINAL_POSITION";

                using (SqlCommand cmd = new SqlCommand(query, connection))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string table = reader.GetString(0);
                        string column = reader.GetString(1);

                        // Полностью исключаем ColumnMetadata
                        if (table.Equals("ColumnMetadata", StringComparison.OrdinalIgnoreCase))
                            continue;

                        // Для таблицы Users — только ограниченный набор столбцов
                        // По скольку столбцы пароль,дата создания учетки 
                        // для связей таблиц не пригодятся
                        if (table.Equals("Users", StringComparison.OrdinalIgnoreCase))
                        {
                            if (column.Equals("Id", StringComparison.OrdinalIgnoreCase) ||
                                column.Equals("Name", StringComparison.OrdinalIgnoreCase) ||
                                column.Equals("Email", StringComparison.OrdinalIgnoreCase))
                            {
                                result.Add($"{table}.{column}");
                            }

                            continue; // пропускаем остальные столбцы из Users
                        }

                        // Все остальные таблицы — без ограничений
                        result.Add($"{table}.{column}");
                    }
                }
            }

            return result;
        }

        private void SetupDataGridView()
        {
            dataGridViewColumns.Columns.Clear();

            // Имя колонки
            var columnNameCol = new DataGridViewTextBoxColumn
            {
                HeaderText = "Имя колонки",
                Name = "ColumnName",
                Width = 150
            };
            dataGridViewColumns.Columns.Add(columnNameCol);

            // Тип данных
            var dataTypeCol = new DataGridViewComboBoxColumn
            {
                HeaderText = "Тип данных",
                Name = "DataType",
                Width = 150
            };
            dataTypeCol.Items.AddRange(new string[]
            {
        "int",
        "bigint",
        "nvarchar(100)",
        "nvarchar(max)",
        "datetime",
        "bit",
        "decimal(18,2)"
            });
            dataGridViewColumns.Columns.Add(dataTypeCol);

            // Nullable
            var nullableCol = new DataGridViewCheckBoxColumn
            {
                HeaderText = "Nullable",
                Name = "IsNullable",
                Width = 70
            };
            dataGridViewColumns.Columns.Add(nullableCol);

            // Первичный ключ
            var pkCol = new DataGridViewCheckBoxColumn
            {
                HeaderText = "Первичный ключ",
                Name = "IsPrimaryKey",
                Width = 100
            };
            dataGridViewColumns.Columns.Add(pkCol);

            // Это цена
            var priceCol = new DataGridViewCheckBoxColumn
            {
                HeaderText = "Это цена",
                Name = "IsPrice",
                Width = 80
            };
            dataGridViewColumns.Columns.Add(priceCol);

            // Показывать в отчетах
            var showInReportCol = new DataGridViewCheckBoxColumn
            {
                HeaderText = "Показывать в отчетах",
                Name = "IsVisibleInReports",
                Width = 130
            };
            dataGridViewColumns.Columns.Add(showInReportCol);

            // Можно изменять
            var editableCol = new DataGridViewCheckBoxColumn
            {
                HeaderText = "Можно изменять",
                Name = "IsEditable",
                Width = 120
            };
            dataGridViewColumns.Columns.Add(editableCol);

            // Связь (foreign key)
            var fkCol = new DataGridViewComboBoxColumn
            {
                HeaderText = "Связь (Таблица.Поле)",
                Name = "ForeignKey",
                Width = 200
            };
            fkCol.Items.Add("");

            // Загрузка существующих таблиц и колонок
            string connectionString = Class_GenerationConnectionString.GetOrCreateConnectionString();
            var tableColumns = GetAllTableColumns(connectionString);
            foreach (var item in tableColumns)
                fkCol.Items.Add(item);

            dataGridViewColumns.Columns.Add(fkCol);

            dataGridViewColumns.AllowUserToAddRows = true;
        }

        private void Form_CreateTable_Load(object sender, EventArgs e)
        {

        }

        private void txtTableName_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnCreateTable_Click(object sender, EventArgs e)
        {
            string tableName = txtTableName.Text.Trim();
            if (string.IsNullOrWhiteSpace(tableName))
            {
                MessageBox.Show("Введите имя таблицы.");
                return;
            }

            if (dataGridViewColumns.Rows.Count == 0)
            {
                MessageBox.Show("Добавьте хотя бы одну колонку.");
                return;
            }

            var columnsSql = new List<string>();
            var foreignKeysSql = new List<string>();
            var columnMetaList = new List<dynamic>();

            bool hasPrimaryKey = false;
            bool userDefinedId = false;

            foreach (DataGridViewRow row in dataGridViewColumns.Rows)
            {
                if (row.IsNewRow) continue;

                string colName = row.Cells["ColumnName"].Value?.ToString()?.Trim();
                bool isPrimaryKey = row.Cells["IsPrimaryKey"].Value != null && (bool)row.Cells["IsPrimaryKey"].Value;

                if (!string.IsNullOrWhiteSpace(colName) && colName.Equals("Id", StringComparison.OrdinalIgnoreCase))
                {
                    userDefinedId = true;
                    if (isPrimaryKey)
                        hasPrimaryKey = true;
                }

                if (isPrimaryKey)
                    hasPrimaryKey = true;
            }

            // Если пользователь не добавил столбец "Id", мы добавим его сами
            if (!userDefinedId || !hasPrimaryKey)
            {
                MessageBox.Show("Столбец [Id] будет автоматически добавлен как PRIMARY KEY.", "Добавление Id", MessageBoxButtons.OK, MessageBoxIcon.Information);
                columnsSql.Add("[Id] INT IDENTITY(1,1) PRIMARY KEY");
            }

            foreach (DataGridViewRow row in dataGridViewColumns.Rows)
            {
                if (row.IsNewRow) continue;

                string columnName = row.Cells["ColumnName"].Value?.ToString()?.Trim();
                string dataType = row.Cells["DataType"].Value?.ToString();
                bool isNullable = row.Cells["IsNullable"].Value != null && (bool)row.Cells["IsNullable"].Value;
                bool isPrimaryKey = row.Cells["IsPrimaryKey"].Value != null && (bool)row.Cells["IsPrimaryKey"].Value;
                bool isPrice = row.Cells["IsPrice"].Value != null && (bool)row.Cells["IsPrice"].Value;
                bool isEditable = row.Cells["IsEditable"].Value != null && (bool)row.Cells["IsEditable"].Value;
                bool isVisible = row.Cells["IsVisibleInReports"].Value != null && (bool)row.Cells["IsVisibleInReports"].Value;
                string foreignKey = row.Cells["ForeignKey"].Value?.ToString();

                if (string.IsNullOrWhiteSpace(columnName) || string.IsNullOrWhiteSpace(dataType))
                {
                    MessageBox.Show("Заполните имя и тип данных для всех колонок.");
                    return;
                }

                string columnSql = $"[{columnName}] {dataType} {(isNullable ? "NULL" : "NOT NULL")}";
                if (isPrimaryKey && userDefinedId)
                {
                    columnSql += " PRIMARY KEY";
                }


                columnsSql.Add(columnSql);

                if (!string.IsNullOrWhiteSpace(foreignKey))
                {
                    var parts = foreignKey.Split('.');
                    if (parts.Length == 2)
                    {
                        string refTable = parts[0];
                        string refColumn = parts[1];
                        string fkName = $"FK_{tableName}_{columnName}_{refTable}_{refColumn}";
                        foreignKeysSql.Add($"CONSTRAINT [{fkName}] FOREIGN KEY ([{columnName}]) REFERENCES [{refTable}]([{refColumn}])");
                    }
                }

                columnMetaList.Add(new
                {
                    Table = tableName,
                    Column = columnName,
                    IsPrice = isPrice,
                    IsEditable = isEditable,
                    IsVisibleInReports = isVisible
                });
            }

            string fullSql = $"CREATE TABLE [{tableName}] (\n    {string.Join(",\n    ", columnsSql)}";
            if (foreignKeysSql.Count > 0)
                fullSql += ",\n    " + string.Join(",\n    ", foreignKeysSql);
            fullSql += "\n);";

            try
            {
                string connectionString = Class_GenerationConnectionString.GetOrCreateConnectionString();
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    using (SqlCommand cmd = new SqlCommand(fullSql, connection))
                        cmd.ExecuteNonQuery();

                    string metaTableSql = @"
IF NOT EXISTS (
    SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'ColumnMeta'
)
BEGIN
    CREATE TABLE ColumnMeta (
        Id INT IDENTITY PRIMARY KEY,
        TableName NVARCHAR(100),
        ColumnName NVARCHAR(100),
        IsPrice BIT,
        IsEditable BIT,
        IsVisibleInReports BIT
    );
END";
                    using (SqlCommand cmd = new SqlCommand(metaTableSql, connection))
                        cmd.ExecuteNonQuery();

                    foreach (var meta in columnMetaList)
                    {
                        string insert = @"
INSERT INTO ColumnMeta (TableName, ColumnName, IsPrice, IsEditable, IsVisibleInReports)
VALUES (@Table, @Column, @IsPrice, @IsEditable, @IsVisible)";
                        using (SqlCommand cmd = new SqlCommand(insert, connection))
                        {
                            cmd.Parameters.AddWithValue("@Table", meta.Table);
                            cmd.Parameters.AddWithValue("@Column", meta.Column);
                            cmd.Parameters.AddWithValue("@IsPrice", meta.IsPrice);
                            cmd.Parameters.AddWithValue("@IsEditable", meta.IsEditable);
                            cmd.Parameters.AddWithValue("@IsVisible", meta.IsVisibleInReports);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }

                MessageBox.Show("Таблица успешно создана!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при создании таблицы:\n" + ex.Message);
            }
        }


    }
}

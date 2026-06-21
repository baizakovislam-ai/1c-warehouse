using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;


namespace _1c
{
    public partial class Form_ManageTable : Form
    {
        private readonly string _connectionString;
        private string _tableName;
        private readonly Class_InventoryManager _manager;
        private string _primaryKeyColumn; // Имя столбца первичного ключа
        private Class_DocumentGenerator _docGenerator;

        public Form_ManageTable(string connectionString)
        {
            _connectionString = connectionString;
            _manager = new Class_InventoryManager(connectionString);
            InitializeLayout();
            _docGenerator = new Class_DocumentGenerator(_connectionString);
            LoadTableList();
        }

        private ComboBox comboBoxTables;
        private TextBox txtSearch;
        private DataGridView dataGridViewRecords;
        private Button btnAdd, btnDelete, btnSearch, btnClear, btnGenerateReport;

        private void InitializeLayout()
        {
            this.Text = "Управление таблицей";
            this.Size = new Size(1000, 600);

            comboBoxTables = new ComboBox { Location = new Point(10, 10), Width = 300 };
            comboBoxTables.SelectedIndexChanged += ComboBoxTables_SelectedIndexChanged;
            this.Controls.Add(comboBoxTables);

            txtSearch = new TextBox { Location = new Point(320, 10), Width = 200 };
            this.Controls.Add(txtSearch);

            Button btnEdit = new Button { Text = "Изменить", Location = new Point(880, 8) };
            btnEdit.Click += btnEdit_Click;
            this.Controls.Add(btnEdit);

            btnSearch = new Button { Text = "Поиск", Location = new Point(530, 8) };
            btnSearch.Click += btnSearch_Click;
            this.Controls.Add(btnSearch);

            btnClear = new Button { Text = "Очистить", Location = new Point(610, 8) };
            btnClear.Click += btnClear_Click;
            this.Controls.Add(btnClear);

            btnAdd = new Button { Text = "Добавить", Location = new Point(700, 8) };
            btnAdd.Click += btnAdd_Click;
            this.Controls.Add(btnAdd);

            btnDelete = new Button { Text = "Удалить", Location = new Point(790, 8) };
            btnDelete.Click += btnDelete_Click;
            this.Controls.Add(btnDelete);

            Label lblTable = new Label
            {
                Text = "Выбор таблицы",
                Location = new Point(10, comboBoxTables.Bottom + 2),
                AutoSize = true
            };
            this.Controls.Add(lblTable);

            Label lblSearch = new Label
            {
                Text = "Поиск по таблице",
                Location = new Point(320, txtSearch.Bottom + 2),
                AutoSize = true
            };
            this.Controls.Add(lblSearch);

            btnGenerateReport = new Button { Text = "Отчёт", Location = new Point(5, lblTable.Bottom + 20) };
            btnGenerateReport.Click += btnGenerateReport_Click;
            this.Controls.Add(btnGenerateReport);


            dataGridViewRecords = new DataGridView
            {
                Location = new Point(10, btnGenerateReport.Bottom + 10),
                Size = new Size(960, this.ClientSize.Height - (btnGenerateReport.Bottom + 20)),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AllowUserToAddRows = true // Для добавления новых строк пользователем
            };
            this.Controls.Add(dataGridViewRecords);

            Button btnLoadStamp = new Button { Text = "Загрузить печать", Location = new Point(150, lblTable.Bottom + 20) };
            btnLoadStamp.Click += (s, e) => _docGenerator.setStamp();
            this.Controls.Add(btnLoadStamp);

        }

        private string GetSavePath(string documentType)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Title = $"Сохранить документ — {documentType}";
                sfd.Filter = "Документы Word (*.docx)|*.docx";
                sfd.FileName = $"{documentType}_{_tableName}_{DateTime.Now:yyyyMMdd_HHmm}.docx";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    return sfd.FileName;
                }
            }
            return null; // Пользователь отменил
        }


        private void LoadTableList()
        {
            comboBoxTables.Items.Clear();
            var tables = _manager.GetUserTables();
            comboBoxTables.Items.AddRange(tables.ToArray());
        }

        private void ComboBoxTables_SelectedIndexChanged(object sender, EventArgs e)
        {
            _tableName = comboBoxTables.SelectedItem?.ToString();
            if (!string.IsNullOrEmpty(_tableName))
            {
                // Определяем имя первичного ключа для выбранной таблицы
                _primaryKeyColumn = GetPrimaryKeyColumn(_tableName);
                LoadData();
            }
        }

        private string GetPrimaryKeyColumn(string tableName)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = @"
                    SELECT c.name
                    FROM sys.indexes i
                    INNER JOIN sys.index_columns ic ON i.object_id = ic.object_id AND i.index_id = ic.index_id
                    INNER JOIN sys.columns c ON ic.object_id = c.object_id AND ic.column_id = c.column_id
                    WHERE i.is_primary_key = 1 AND OBJECT_NAME(i.object_id) = @tableName";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@tableName", tableName);
                    var result = cmd.ExecuteScalar();
                    return result?.ToString() ?? "";
                }
            }
        }

        private void LoadData(string filter = "")
        {
            if (string.IsNullOrEmpty(_tableName)) return;

            dataGridViewRecords.DataSource = null;

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = $"SELECT * FROM [{_tableName}]";
                if (!string.IsNullOrWhiteSpace(filter))
                    query += $" WHERE {filter}";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    dataGridViewRecords.DataSource = dt;
                }
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_tableName)) return;

            dataGridViewRecords.EndEdit();
            dataGridViewRecords.BindingContext[dataGridViewRecords.DataSource]?.EndCurrentEdit();

            // Берём последнюю строку перед "новой"
            var rowIndex = dataGridViewRecords.Rows.Count - 2;
            if (rowIndex < 0) return;

            var row = dataGridViewRecords.Rows[rowIndex];
            if (IsRowEmpty(row))
            {
                MessageBox.Show("Строка пустая. Заполните данные перед добавлением.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var values = new Dictionary<string, object>();
            foreach (DataGridViewColumn col in dataGridViewRecords.Columns)
            {
                if (col.Name == _primaryKeyColumn) continue; // Id не трогаем
                values[col.Name] = row.Cells[col.Index].Value ?? DBNull.Value;
            }

            if (_manager.AddEntry(_tableName, values))
            {
                LoadData();
                MessageBox.Show("Строка успешно добавлена.", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Ошибка при добавлении строки.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool IsRowEmpty(DataGridViewRow row)
        {
            foreach (DataGridViewCell cell in row.Cells)
            {
                if (cell.Value != null && cell.Value != DBNull.Value && !string.IsNullOrWhiteSpace(cell.Value.ToString()))
                    return false;
            }
            return true;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewRecords.SelectedRows.Count == 0 || string.IsNullOrEmpty(_tableName)) return;

            var selectedRow = dataGridViewRecords.SelectedRows[0];
            var idObj = selectedRow.Cells[_primaryKeyColumn].Value;
            if (idObj == null) return;

            var oldValues = new Dictionary<string, object>();
            foreach (DataGridViewColumn col in dataGridViewRecords.Columns)
                oldValues[col.Name] = selectedRow.Cells[col.Index].Value;

            int id = Convert.ToInt32(idObj);
            if (_manager.DeleteRecord(_tableName, id))
            {
                LoadData();
                MessageBox.Show("Успешно удален!");

                }
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // Form_ManageTable
            // 
            this.ClientSize = new System.Drawing.Size(282, 253);
            this.Name = "Form_ManageTable";
            this.Load += new System.EventHandler(this.Form_ManageTable_Load);
            this.ResumeLayout(false);

        }


        private void Form_ManageTable_Load(object sender, EventArgs e)
        {

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_tableName)) return;

            string searchText = txtSearch.Text.Trim();
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                var col = dataGridViewRecords.Columns[0];
                string filter = $"[{col.Name}] LIKE '%{searchText.Replace("'", "''")}%'";
                LoadData(filter);
            }
        }


        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridViewRecords.SelectedRows.Count == 0 || string.IsNullOrEmpty(_tableName)) return;
            if (string.IsNullOrEmpty(_primaryKeyColumn))
            {
                MessageBox.Show("Не найден первичный ключ для таблицы.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var selectedRow = dataGridViewRecords.SelectedRows[0];
            var idObj = selectedRow.Cells[_primaryKeyColumn].Value;
            if (idObj == null)
            {
                MessageBox.Show("Выбранная строка не содержит значения первичного ключа.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int id = Convert.ToInt32(idObj);

            // Получаем старые значения из строки
            var oldValues = new Dictionary<string, object>();
            foreach (DataGridViewColumn col in dataGridViewRecords.Columns)
            {
                oldValues[col.Name] = selectedRow.Cells[col.Index].Value;
            }

            // Получаем новые значения из UI
            var updatedValues = new Dictionary<string, object>();
            foreach (DataGridViewColumn col in dataGridViewRecords.Columns)
            {
                if (col.Name == _primaryKeyColumn) continue; // ключ не обновляем
                updatedValues[col.Name] = selectedRow.Cells[col.Index].Value ?? DBNull.Value;
            }

            bool success = _manager.UpdateRecord(_tableName, id, updatedValues);
            if (success)
            {
                MessageBox.Show("Запись успешно обновлена.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
            }
            else
            {
                MessageBox.Show("Ошибка при обновлении записи.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnClear_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            LoadData();
        }

        private void btnGenerateReport_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_tableName)) return;
            MessageBox.Show($"Генерация отчёта для таблицы: {_tableName} (логика добавляется отдельно).", "Отчёт", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}

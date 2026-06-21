using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Xceed.Document.NET;
using Xceed.Words.NET;

namespace _1c
{
    public partial class Form_DocumentCreator : Form
    {
        private readonly string _connectionString;

        private ComboBox comboBoxTables;
        private DataGridView dataGridView;
        private Button btnCreateDoc;
        private Button btnSelectStamp;
        private TextBox txtDocTitle;
        private string _stampPath = null;

        public Form_DocumentCreator(string connectionString)
        {
            _connectionString = connectionString;
            InitializeComponents();
            LoadTables();
        }

        private void InitializeComponents()
        {
            this.Text = "Создание документа";
            this.Size = new Size(900, 600);

            comboBoxTables = new ComboBox
            {
                Location = new Point(10, 10),
                Width = 300,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            comboBoxTables.SelectedIndexChanged += ComboBoxTables_SelectedIndexChanged;
            this.Controls.Add(comboBoxTables);

            dataGridView = new DataGridView
            {
                Location = new Point(10, 50),
                Size = new Size(860, 440),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                AllowUserToAddRows = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            this.Controls.Add(dataGridView);

            btnCreateDoc = new Button
            {
                Text = "Создать документ",
                Location = new Point(10, 500),
                Size = new Size(150, 30)
            };
            btnCreateDoc.Click += BtnCreateDoc_Click;
            this.Controls.Add(btnCreateDoc);

            btnSelectStamp = new Button
            {
                Text = "Выбрать печать",
                Location = new Point(180, 500),
                Size = new Size(150, 30)
            };
            btnSelectStamp.Click += BtnSelectStamp_Click;
            this.Controls.Add(btnSelectStamp);

            Label lblTitle = new Label
            {
                Text = "Название документа:",
                Location = new Point(350, 505),
                AutoSize = true
            };
            this.Controls.Add(lblTitle);

            txtDocTitle = new TextBox
            {
                Location = new Point(480, 500),
                Size = new Size(300, 30)
            };
            this.Controls.Add(txtDocTitle);
        }

        private void BtnSelectStamp_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog
            {
                Filter = "Изображения (*.png;*.jpg)|*.png;*.jpg",
                Title = "Выберите файл печати"
            };

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                _stampPath = ofd.FileName;
                MessageBox.Show("Печать выбрана!", "Инфо", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void LoadTables()
        {
            List<string> tables = new List<string>();

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string query = "SELECT name FROM sys.tables WHERE type = 'U' ORDER BY name";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            tables.Add(reader.GetString(0));
                        }
                    }
                }

                comboBoxTables.Items.Clear();
                comboBoxTables.Items.AddRange(tables.ToArray());

                if (comboBoxTables.Items.Count > 0)
                    comboBoxTables.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки списка таблиц:\n" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ComboBoxTables_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedTable = comboBoxTables.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(selectedTable))
                return;

            LoadTableColumns(selectedTable);
        }

        private void LoadTableColumns(string tableName)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string query = @"
                        SELECT COLUMN_NAME, DATA_TYPE
                        FROM INFORMATION_SCHEMA.COLUMNS
                        WHERE TABLE_NAME = @TableName
                        ORDER BY ORDINAL_POSITION";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@TableName", tableName);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            DataTable schemaTable = new DataTable();
                            schemaTable.Columns.Add("ColumnName", typeof(string));
                            schemaTable.Columns.Add("DataType", typeof(string));

                            while (reader.Read())
                            {
                                schemaTable.Rows.Add(reader.GetString(0), reader.GetString(1));
                            }

                            DataTable dt = new DataTable();
                            foreach (DataRow row in schemaTable.Rows)
                            {
                                string colName = (string)row["ColumnName"];
                                string dataType = (string)row["DataType"];

                                Type colType = typeof(string);
                                if (dataType.Contains("int")) colType = typeof(int);
                                else if (dataType == "bit") colType = typeof(bool);
                                else if (dataType.Contains("decimal") || dataType.Contains("numeric") || dataType == "money") colType = typeof(decimal);
                                else if (dataType.Contains("date") || dataType.Contains("time")) colType = typeof(DateTime);

                                dt.Columns.Add(colName, colType);
                            }

                            dataGridView.DataSource = dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки структуры таблицы:\n" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void Form_DocumentCreator_Load(object sender, EventArgs e)
        {
            //Пока шо пусто, придумай че нибудь
        }

        private void BtnCreateDoc_Click(object sender, EventArgs e)
        {
            if (comboBoxTables.SelectedItem == null)
            {
                MessageBox.Show("Выберите таблицу.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dataGridView.Rows.Count == 0)
            {
                MessageBox.Show("Нет данных для сохранения.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string tableName = comboBoxTables.SelectedItem.ToString();
            string docTitle = string.IsNullOrWhiteSpace(txtDocTitle.Text) ? "Документ" : txtDocTitle.Text.Trim();

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Документы Word (*.docx)|*.docx";
                sfd.FileName = $"{docTitle}_{DateTime.Now:yyyyMMdd_HHmm}.docx";
                sfd.Title = "Сохранить документ";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (var doc = DocX.Create(sfd.FileName))
                        {
                            doc.InsertParagraph(docTitle).FontSize(16).Bold().Alignment = Alignment.center;
                            doc.InsertParagraph($"Дата создания: {DateTime.Now:dd.MM.yyyy HH:mm}").SpacingAfter(15);

                            int rows = dataGridView.Rows.Count;
                            int cols = dataGridView.Columns.Count;
                            int dataRows = dataGridView.AllowUserToAddRows ? rows - 1 : rows;

                            if (dataRows <= 0)
                            {
                                MessageBox.Show("Нет заполненных строк для сохранения.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                return;
                            }

                            var table = doc.AddTable(dataRows + 1, cols);
                            table.Alignment = Alignment.left;
                            table.Design = TableDesign.LightListAccent1;

                            for (int c = 0; c < cols; c++)
                            {
                                table.Rows[0].Cells[c].Paragraphs[0].Append(dataGridView.Columns[c].HeaderText ?? dataGridView.Columns[c].Name).Bold();
                            }

                            for (int r = 0; r < dataRows; r++)
                            {
                                var row = dataGridView.Rows[r];
                                for (int c = 0; c < cols; c++)
                                {
                                    var val = row.Cells[c].Value;
                                    table.Rows[r + 1].Cells[c].Paragraphs[0].Append(val?.ToString() ?? "");
                                }
                            }

                            doc.InsertTable(table);

                            doc.InsertParagraph("\nОтправитель: _________________________").SpacingBefore(20);
                            doc.InsertParagraph("Получитель: ________________________");
                            doc.InsertParagraph("Экспедитор: ______________________");
                            doc.InsertParagraph("\nДата: _____________     Подпись: ________________").SpacingBefore(20);

                            if (!string.IsNullOrEmpty(_stampPath) && File.Exists(_stampPath))
                            {
                                var image = doc.AddImage(_stampPath);
                                var picture = image.CreatePicture();
                                picture.Width = 120;
                                picture.Height = 120;

                                var p = doc.InsertParagraph();
                                p.AppendPicture(picture).Alignment = Alignment.right;
                            }

                            doc.Save();
                        }

                        MessageBox.Show("Документ успешно создан!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка при создании документа:\n" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}

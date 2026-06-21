using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xceed.Words.NET;
using System.Windows.Forms;
using System.Reflection;
using System.IO;
using System.Data.SqlClient;
using Xceed.Document.NET;

namespace _1c
{
    public class Class_DocumentGenerator
    {
        private readonly string _connectionString;
        private string _stampPath;
        public Class_DocumentGenerator(string connectionString)
        {
            _connectionString = connectionString;
        }

        public void setStamp()
        {
            OpenFileDialog ofd = new OpenFileDialog
            {
                Title = "Выберите файл печати",
                Filter = "Файлы изображений (*.png;*.jpg)|*.png;*.jpg",
                Multiselect = false
            };

            if(ofd.ShowDialog() == DialogResult.OK)
            {
                string selectedPath = ofd.FileName;

                if(File.Exists(selectedPath) &&
                    (selectedPath.EndsWith(".png",StringComparison.OrdinalIgnoreCase) ||
                     selectedPath.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase)))
                {
                    _stampPath = selectedPath;
                    MessageBox.Show("Печать успешно загружена!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Неверный формат файла или файл не найден.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private Dictionary<string, bool> GetColumnsFlag(string tableName)
        {
            var result = new Dictionary<string, bool>();
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = @"
            SELECT ColumnName, IsPrice, IncludeInReports
            FROM ColumnMetadata
            WHERE TableName = @TableName";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@TableName", tableName);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string columnName = reader.GetString(0);
                            bool isPrice = reader.GetBoolean(1);
                            bool includeInReports = reader.GetBoolean(2);

                            // Мы включаем только те столбцы, которые являются ценой или должны быть в отчётах
                            result[columnName] = isPrice || includeInReports;
                        }
                    }
                }
            }
            return result;
        }

        private void InsertStamp(DocX doc)
        {
            if(!string.IsNullOrEmpty(_stampPath) && File.Exists(_stampPath))
            {
                var image = doc.AddImage(_stampPath);
                var picture = image.CreatePicture();
                picture.Width = 150;
                picture.Height = 150;

                var p = doc.InsertParagraph();
                p.AppendPicture(picture).Alignment = Alignment.right;
            }
        }

        private void AppendTableData(DocX doc, string tableName,Dictionary<string, object>data, string title)
        {
            doc.InsertParagraph(title).Bold().SpacingAfter(5);

            var meta = GetColumnsFlag(tableName);
            var filtered = data.Where(kv => meta.ContainsKey(kv.Key)).ToList();
            var table = doc.AddTable(filtered.Count, 2);
            table.Alignment = Alignment.left;
            table.Design = TableDesign.LightListAccent1;

            for(int i = 0; i < filtered.Count;i++)
            {
                table.Rows[i].Cells[0].Paragraphs[0].Append(filtered[i].Key);
                table.Rows[i].Cells[1].Paragraphs[0].Append(filtered[i].Value?.ToString() ?? "");
            }
            doc.InsertTable(table);
        }

        public void GenerateArrivalDoc(string tableName, Dictionary<string, object> data, string savePath)
        {
            if (GetColumnsFlag(tableName).Count == 0) return;

            using (var doc = DocX.Create(savePath))
            {
                doc.InsertParagraph("ПРИХОДНАЯ НАКЛАДНАЯ").FontSize(16).Bold().Alignment = Alignment.center;
                doc.InsertParagraph($"Дата: {DateTime.Now:dd.MM.yyyy HH:mm}").SpacingAfter(10);
                AppendTableData(doc, tableName, data, "Поступивший товар:");
                InsertStamp(doc);
                try
                {
                    doc.Save();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при сохранении документа: " + ex.Message);
                }
            }
        }

        public void GenerateTransferDoc(string tableName, Dictionary<string, object> data, int deltaQty, string savePath)
        {
            if (GetColumnsFlag(tableName).Count == 0) return;

            using (var doc = DocX.Create(savePath))
            {
                doc.InsertParagraph("НАКЛАДНАЯ О ПЕРЕМЕЩЕНИИ").FontSize(16).Bold().Alignment = Alignment.center;
                doc.InsertParagraph($"Дата: {DateTime.Now:dd.MM.yyyy HH:mm}").SpacingAfter(10);
                doc.InsertParagraph($"Изменение количества: {deltaQty:+#;-#} ед.").SpacingAfter(10);
                AppendTableData(doc, tableName, data, "Информация о товаре:");
                InsertStamp(doc);
                try
                {
                    doc.Save();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при сохранении документа: " + ex.Message);
                }
            }
        }

        public void GenerateWriteOffDoc(string tableName, Dictionary<string, object> data, string savePath)
        {
            if (GetColumnsFlag(tableName).Count == 0) return;

            using (var doc = DocX.Create(savePath))
            {
                doc.InsertParagraph("АКТ О СПИСАНИИ ТОВАРА").FontSize(16).Bold().Alignment = Alignment.center;
                doc.InsertParagraph($"Дата: {DateTime.Now:dd.MM.yyyy HH:mm}").SpacingAfter(10);
                AppendTableData(doc, tableName, data, "Списанный товар:");
                InsertStamp(doc);
                try
                {
                    doc.Save();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при сохранении документа: " + ex.Message);
                }

            }
        }
    }
}
